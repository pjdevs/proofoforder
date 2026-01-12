namespace EventShared
{
    public class OrderCreatedEvent
    {
        public required Guid OrderId { get; init; }
        public required string SellerId { get; init; }
        public required decimal Amount { get; init; }
        public required string Currency { get; init; }
        public required DateTime Date { get; init; }
    }
}
