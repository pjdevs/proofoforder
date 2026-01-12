using AccountingConsumer;
using EventShared;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<OrderCreatedConsumer>();
builder.Services.Configure<DatabaseSettings>(
    builder.Configuration.GetSection("ProofOfOrderDatabase")
);
builder.Services.Configure<KafkaSettings>(
    builder.Configuration.GetSection("Kafka")
);
builder.Services.AddSingleton<AccountingService>();

IHost host = builder.Build();
host.Run();
