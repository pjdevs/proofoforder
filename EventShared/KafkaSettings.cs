namespace EventShared
{
    public class KafkaSettings
    {
        public required string BootstrapServers { get; init; }
        public required string GroupId { get; init; }
        public required string OrderCreatedTopic { get; init; }
    }
}
