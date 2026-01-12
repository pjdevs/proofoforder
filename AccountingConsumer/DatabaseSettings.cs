namespace AccountingConsumer
{
    public class DatabaseSettings
    {
        public string ConnectionString { get; set; } = null!;

        public string DatabaseName { get; set; } = null!;

        public string AccountingCollectionName { get; set; } = null!;
    }
}
