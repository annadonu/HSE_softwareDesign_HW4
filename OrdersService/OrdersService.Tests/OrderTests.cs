using VyshMarket.Contracts;
using Xunit;
using OrdersService.Models.Orders;

namespace OrdersService.Tests;

public sealed class OrderTests
{
    private static Order Create()
    {
        return new Order(
            new UserId(Guid.NewGuid()),
            new Money(300),
            new OrderDescription("Худи"),
            DateTimeOffset.UtcNow);
    }

    [Fact]
    public void CreatedOrderAwaitsPayment()
    {
        var order = Create();
        Assert.Equal(OrderStatus.New, order.Status);
        Assert.NotEqual(Guid.Empty, order.Id.Value);
    }

    [Theory]
    [InlineData(true, OrderStatus.Finished)]
    [InlineData(false, OrderStatus.Cancelled)]
    public void FinalStatusCannotChange(bool paid, OrderStatus expected)
    {
        var order = Create();
        order.ApplyPayment(paid);
        order.ApplyPayment(paid);
        order.ApplyPayment(!paid);

        Assert.Equal(expected, order.Status);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void EmptyDescriptionIsRejected(string value)
    {
        Assert.Throws<ArgumentException>(() => new OrderDescription(value));
    }

    [Fact]
    public void FreeOrderIsRejected()
    {
        Assert.Throws<ArgumentException>(() => new Order(
            new UserId(Guid.NewGuid()),
            new Money(0),
            new OrderDescription("Кофе"),
            DateTimeOffset.UtcNow));
    }

    [Fact]
    public void EmptyIdentifierIsRejected()
    {
        Assert.Throws<ArgumentException>(() => new OrderId(Guid.Empty));
    }
}
