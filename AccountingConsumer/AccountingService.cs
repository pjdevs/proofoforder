using EventShared;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AccountingConsumer
{
    public class AccountingService
    {
        private readonly IMongoCollection<OrderAccounting> _accountingCollection;

        public AccountingService(
            IOptions<DatabaseSettings> databaseSettings
        )
        {
            MongoClient mongoClient = new MongoClient(
                databaseSettings.Value.ConnectionString
            );

            IMongoDatabase mongoDatabase = mongoClient.GetDatabase(
                databaseSettings.Value.DatabaseName
            );

            _accountingCollection = mongoDatabase.GetCollection<OrderAccounting>(
                databaseSettings.Value.AccountingCollectionName
            );
        }

        public void Setup()
        {
            _accountingCollection.Indexes.CreateOne(
                new CreateIndexModel<OrderAccounting>(
                    Builders<OrderAccounting>.IndexKeys
                        .Ascending(o => o.OrderId),
                    new CreateIndexOptions { Unique = true }
                )
            );
        }

        public async Task CreateAccountingAsync(OrderAccountingRequest request)
        {
            await _accountingCollection.InsertOneAsync(new OrderAccounting
            {
                OrderId = request.OrderId,
                SellerId = request.SellerId,
                Currency = request.Currency,
                GrossAmount = request.Amount,
                CommissionAmount = request.Amount * 0.1m, // magic business computation
                NetAmount = request.Amount * 0.9m, // magic business computation
                OrderDate = request.OrderDate,
                PayoutDate = request.OrderDate + TimeSpan.FromDays(1), // magic business computation
            });
        }
    }
}
