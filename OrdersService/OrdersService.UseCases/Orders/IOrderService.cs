using VyshMarket.Contracts;
using OrdersService.Models.Orders;

namespace OrdersService.UseCases.Orders;

public interface IOrderService
{
    Task<Order> CreateAsync(UserId user, Money amount, OrderDescription description, CancellationToken token);
    Task<IReadOnlyList<Order>> ListAsync(UserId user, CancellationToken token);
    Task<OrderStatus> GetStatusAsync(UserId user, OrderId id, CancellationToken token);
}
