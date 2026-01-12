using Microsoft.AspNetCore.Mvc;

namespace OrderApi
{
    public static class OrderEndpoints
    {
        public static IEndpointRouteBuilder MapOrdersEndpoints(
            this IEndpointRouteBuilder endpoints
        )
        {
            endpoints.MapPost("/orders", CreateOrderAsync);
            endpoints.MapGet("/orders/{id:guid}", GetOrderAsync);

            return endpoints;
        }

        private static async Task<IResult> CreateOrderAsync(
            [FromBody] CreateOrderRequest request,
            OrderService orderService
        )
        {
            await orderService.CreateAsync(new Order
            {
                OrderId = Guid.NewGuid(),
                SellerId = request.SellerId,
                Amount = request.Amount,
                Currency = request.Currency,
                Items = request.Items,
                Date = DateTime.Now
            });

            return Results.Created();
        }

        private static async Task<IResult> GetOrderAsync(
            [FromRoute] Guid id,
            OrderService orderService
        )
        {
            Order? order = await orderService.GetAsync(id);

            return order is null
                ? Results.NotFound()
                : Results.Ok(order);
        }
    }
}
