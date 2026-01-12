using EventShared;
using Microsoft.AspNetCore.Diagnostics;
using OrderApi;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<DatabaseSettings>(
    builder.Configuration.GetSection("ProofOfOrderDatabase")
);
builder.Services.Configure<KafkaSettings>(
    builder.Configuration.GetSection("Kafka")
);
builder.Services.AddSingleton<OrderService>();

WebApplication app = builder.Build();

app.UseHttpsRedirection();
app.MapOrdersEndpoints();
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.ContentType = "application/json";

        Exception? exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        if (exception is BadHttpRequestException badRequestEx)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;

            await context.Response.WriteAsJsonAsync(new
            {
                error = "Invalid JSON payload",
                details = badRequestEx.InnerException?.Message ?? badRequestEx.Message
            });
        }
        else
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsJsonAsync(new
            {
                error = "Internal server error"
            });
        }
    });
});

app.Run();
