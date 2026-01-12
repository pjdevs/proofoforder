using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OrderApi
{
    public class Order
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; init; }

        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public required Guid OrderId { get; init; }
        public required string SellerId { get; init; }
        public required decimal Amount { get; init; }
        public required string Currency { get; init; }
        public required OrderItem[] Items { get; init; }
        public required DateTime Date { get; init; }
    }

    public class CreateOrderRequest
    {
        public required Guid OrderId { get; init; }
        public required string SellerId { get; init; }
        public required decimal Amount { get; init; }
        public required string Currency { get; init; }
        public required OrderItem[] Items { get; init; }
    }

    public class OrderItem
    {
        public required int ProductId {  get; init; }
        public required string ProductName { get; init; }
        public required int Price { get; init; }
        public required int Amount { get; init; }
    }
}
