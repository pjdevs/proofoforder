using Confluent.Kafka;
using EventShared;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace AccountingConsumer
{
    public class OrderCreatedConsumer : BackgroundService
    {
        private readonly ILogger<OrderCreatedConsumer> _logger;
        private readonly AccountingService _accountingService;
        private readonly ConsumerConfig _config;
        private IConsumer<string, OrderCreatedEvent>? _consumer;
        private readonly string _orderCreatedTopic;

        public OrderCreatedConsumer(
            ILogger<OrderCreatedConsumer> logger,
            IOptions<KafkaSettings> kafkaSettings,
            AccountingService accountingService
        )
        {
            _logger = logger;
            _config = new ConsumerConfig
            {
                BootstrapServers = kafkaSettings.Value.BootstrapServers,
                GroupId = kafkaSettings.Value.GroupId,
                Acks = Acks.All,
                RetryBackoffMs = 100,
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = true
            };
            _orderCreatedTopic = kafkaSettings.Value.OrderCreatedTopic;
            _accountingService = accountingService;
            
        }

        public override Task StartAsync(CancellationToken cancellationToken)
        {
            _consumer = new ConsumerBuilder<string, OrderCreatedEvent>(_config)
                .SetValueDeserializer(new KafkaJsonDeserializer<OrderCreatedEvent>())
                .Build();
            _consumer.Subscribe(_orderCreatedTopic);

            return base.StartAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Yield();

            _accountingService.Setup();

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Yield();

                try
                {
                    ConsumeResult<string, OrderCreatedEvent>? result = _consumer?.Consume(stoppingToken);

                    if (result?.Message.Value == null)
                    {
                        _logger.LogWarning("Received null or malformed order event");
                        continue;
                    }

                    await HandleOrderAsync(result.Message.Value);
                }
                catch (OperationCanceledException _)
                {
                    _logger.LogInformation("Worker cancelled");
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "Kafka consume error: {Reason}", ex.Error.Reason);
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Failed to deserialize Kafka message");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error processing Kafka message");
                    // Send message to DLQ or handle error etc
                }
            }
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            if (_consumer != null)
            {
                _logger.LogInformation("Closing Kafka consumer...");
                _consumer.Close();
                _consumer.Dispose();
            }

            await base.StopAsync(cancellationToken);
        }

        private async Task HandleOrderAsync(OrderCreatedEvent eventValue)
        {
            _logger.LogInformation("Order {orderId} created. Saving accountings...", eventValue.OrderId);

            await _accountingService.CreateAccountingAsync(new OrderAccountingRequest
            {
                OrderId = eventValue.OrderId,
                SellerId = eventValue.SellerId,
                Amount = eventValue.Amount,
                Currency = eventValue.Currency,
                OrderDate = eventValue.Date
            });

            _logger.LogInformation("Accouting saved.");
        }
    }
}
