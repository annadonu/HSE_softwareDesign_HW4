using VyshMarket.Contracts;
using OrdersService.Models.Orders;

namespace OrdersService.Presentation.Contracts;

public sealed record OrderResponse(
    Guid Id, Guid UserId, decimal Amount, string Description, string Status, DateTimeOffset CreatedAt)
{
    public static OrderResponse From(Order order)
    {
        return new OrderResponse(
            order.Id.Value,
            order.UserId.Value,
            order.Amount.Value,
            order.Description.Value,
            order.Status.ToString().ToUpperInvariant(),
            order.CreatedAt);
    }
}
