using VyshMarket.Contracts;

namespace OrdersService.Models.Orders;

public sealed class Order
{
    public OrderId Id { get; private set; }
    public UserId UserId { get; private set; }
    public Money Amount { get; private set; }
    public OrderDescription Description { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public OrderStatus Status { get; private set; }

    public Order(UserId userId, Money amount, OrderDescription description, DateTimeOffset createdAt)
    {
        amount.EnsurePositive();
        Id = new OrderId(Guid.NewGuid());
        UserId = userId;
        Amount = amount;
        Description = description;
        CreatedAt = createdAt;
        Status = OrderStatus.New;
    }

    public void ApplyPayment(bool successful)
    {
        if (Status == OrderStatus.New)
        {
            Status = successful ? OrderStatus.Finished : OrderStatus.Cancelled;
        }
    }
}
