using VyshMarket.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using OrdersService.Presentation.Contracts;
using OrdersService.Models.Orders;
using OrdersService.UseCases.Orders;

namespace OrdersService.Presentation.Endpoints;

public static class OrdersEndpoints
{
    public static void MapOrdersEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/orders").WithTags("Заказы");

        group.MapPost("", CreateAsync)
            .WithSummary("Создать заказ и запустить оплату")
            .Produces<OrderResponse>(202);

        group.MapGet("", ListAsync)
            .WithSummary("Получить свои заказы")
            .Produces<OrderResponse[]>();

        group.MapGet("/{orderId:guid}/status", StatusAsync)
            .WithSummary("Проверить статус заказа")
            .ProducesProblem(404);
    }

    private static async Task<IResult> CreateAsync(
        [FromHeader(Name = "X-User-Id")] Guid userId,
        CreateOrderBody body,
        IOrderService service,
        CancellationToken token)
    {
        var order = await service.CreateAsync(
            new UserId(userId),
            new Money(body.Amount),
            new OrderDescription(body.Description),
            token);

        return Results.Accepted($"/orders/{order.Id.Value}/status", OrderResponse.From(order));
    }

    private static async Task<IResult> ListAsync(
        [FromHeader(Name = "X-User-Id")] Guid userId,
        IOrderService service,
        CancellationToken token)
    {
        var orders = await service.ListAsync(new UserId(userId), token);
        return Results.Ok(orders.Select(OrderResponse.From));
    }

    private static async Task<IResult> StatusAsync(
        [FromHeader(Name = "X-User-Id")] Guid userId,
        Guid orderId,
        IOrderService service,
        CancellationToken token)
    {
        var status = await service.GetStatusAsync(new UserId(userId), new OrderId(orderId), token);
        return Results.Ok(new { orderId, status = status.ToString().ToUpperInvariant() });
    }
}
