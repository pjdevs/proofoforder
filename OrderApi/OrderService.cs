using Confluent.Kafka;
using EventShared;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace OrderApi
{
    public class OrderService
    {
        private readonly IMongoCollection<Order> _ordersCollection;
        private readonly IProducer<string, OrderCreatedEvent> _eventProducer;
        private readonly string _orderCreatedTopic;

        public OrderService(
            IOptions<DatabaseSettings> databaseSettings,
            IOptions<KafkaSettings> kafkaSettings
        )
        {
            // MongoDB

            MongoClient mongoClient = new MongoClient(
                databaseSettings.Value.ConnectionString
            );

            IMongoDatabase mongoDatabase = mongoClient.GetDatabase(
                databaseSettings.Value.DatabaseName
            );

            _ordersCollection = mongoDatabase.GetCollection<Order>(
                databaseSettings.Value.OrdersCollectionName
            );
            _ordersCollection.Indexes.CreateOne(
                new CreateIndexModel<Order>(
                    Builders<Order>.IndexKeys
                        .Ascending(o => o.OrderId),
                    new CreateIndexOptions { Unique = true }
                )
            );

            // Kafka
            var config = new ProducerConfig
            {
                BootstrapServers = kafkaSettings.Value.BootstrapServers,
                Acks = Acks.All,            // Wait for all replicas to acknowledge
                EnableIdempotence = true,   // Ensure exactly-once semantics
                MessageSendMaxRetries = 3,  // Retry 3 times
                RetryBackoffMs = 100        // Wait 100ms between retries
            };

            _orderCreatedTopic = kafkaSettings.Value.OrderCreatedTopic;

            _eventProducer = new ProducerBuilder<string, OrderCreatedEvent>(config)
                .SetValueSerializer(new KafkaJsonSerializer<OrderCreatedEvent>())
                .Build();
        }

        public async Task<Order?> GetAsync(Guid id) =>
            await _ordersCollection.Find(x => x.OrderId == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Order newOrder)
        {
            await _ordersCollection.InsertOneAsync(newOrder);
            await _eventProducer.ProduceAsync(
                _orderCreatedTopic,
                new Message<string, OrderCreatedEvent>
                {
                    Key = newOrder.OrderId.ToString(),
                    Value = new OrderCreatedEvent
                    {
                        OrderId = newOrder.OrderId,
                        SellerId = newOrder.SellerId,
                        Amount = newOrder.Amount,
                        Currency = newOrder.Currency,
                        Date = newOrder.Date
                    }
                }
            );
        }
    }
}
