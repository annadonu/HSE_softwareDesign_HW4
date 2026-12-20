using VyshMarket.Contracts;
using OrdersService.Models.Orders;

namespace OrdersService.UseCases.Data;

public interface IDataContext
{
    void Add(Order order, PaymentRequested message);
    Task<Order?> FindAsync(OrderId id, CancellationToken token);
    Task<IReadOnlyList<Order>> ListAsync(UserId userId, CancellationToken token);
    Task SaveAsync(CancellationToken token);
}
