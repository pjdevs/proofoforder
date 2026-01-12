using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AccountingConsumer
{
    public class OrderAccounting
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; init; }

        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public required Guid OrderId { get; init; }
        public required string SellerId { get; init; }
        public required string Currency { get; init; }

        public required decimal GrossAmount { get; init; }
        public required decimal CommissionAmount { get; init; }
        public required decimal NetAmount { get; init; }

        public required DateTime OrderDate { get; init; }
        public required DateTime PayoutDate { get; init; }
    }

    public class OrderAccountingRequest
    {
        public required Guid OrderId { get; init; }
        public required string SellerId { get; init; }
        public required string Currency { get; init; }
        public required decimal Amount { get; init; }
        public required DateTime OrderDate { get; init; }
    }
}
