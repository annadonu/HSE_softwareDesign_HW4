using VyshMarket.Contracts;
using OrdersService.Models.Orders;
using OrdersService.UseCases.Data;

namespace OrdersService.UseCases.Orders;

public sealed class OrderService(IDataContext data, TimeProvider clock) : IOrderService
{
    public async Task<Order> CreateAsync(
        UserId user, Money amount, OrderDescription description, CancellationToken token)
    {
        var order = new Order(user, amount, description, clock.GetUtcNow());
        var message = new PaymentRequested(new MessageId(Guid.NewGuid()), order.Id, user, amount);

        data.Add(order, message);
        await data.SaveAsync(token);
        return order;
    }

    public Task<IReadOnlyList<Order>> ListAsync(UserId user, CancellationToken token)
    {
        return data.ListAsync(user, token);
    }

    public async Task<OrderStatus> GetStatusAsync(UserId user, OrderId id, CancellationToken token)
    {
        var order = await data.FindAsync(id, token);

        if (order == null || order.UserId != user)
        {
            throw new NotFoundException("Заказ не найден.");
        }

        return order.Status;
    }
}
