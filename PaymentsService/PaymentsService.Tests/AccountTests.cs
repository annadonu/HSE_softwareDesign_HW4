using VyshMarket.Contracts;
using Xunit;
using PaymentsService.Models.Accounts;
using PaymentsService.Models.Payments;

namespace PaymentsService.Tests;

public sealed class AccountTests
{
    private readonly Account account = new(new UserId(Guid.NewGuid()), DateTimeOffset.UtcNow);

    [Fact]
    public void NewAccountHasZeroBalance()
    {
        Assert.Equal(0m, account.Balance.Value);
    }

    [Fact]
    public void ExactBalanceCanBeSpent()
    {
        account.Deposit(new Money(10.01m));
        account.Deposit(new Money(5.02m));
        Assert.True(account.TryDebit(new Money(15.03m)));
        Assert.Equal(0m, account.Balance.Value);
    }

    [Fact]
    public void ZeroDepositIsRejected()
    {
        Assert.Throws<ArgumentException>(() => account.Deposit(new Money(0)));
    }

    [Fact]
    public void InvalidAmountsAreRejected()
    {
        Assert.Throws<ArgumentException>(() => new Money(-1));
        Assert.Throws<ArgumentException>(() => new Money(0.001m));
        Assert.Throws<ArgumentException>(() => new Money(Money.Maximum + 1));
    }

    [Theory]
    [InlineData(0, PaymentStatus.InsufficientFunds, 0)]
    [InlineData(500, PaymentStatus.Succeeded, 200)]
    public void PaymentReflectsDebitedAmount(int initial, PaymentStatus expected, int remaining)
    {
        if (initial > 0)
        {
            account.Deposit(new Money(initial));
        }

        var payment = new Payment(Request(), account, DateTimeOffset.UtcNow);
        Assert.Equal(expected, payment.Status);
        Assert.Equal(remaining, account.Balance.Value);
    }

    [Fact]
    public void MissingAccountProducesFailure()
    {
        var payment = new Payment(Request(), null, DateTimeOffset.UtcNow);
        Assert.Equal(PaymentStatus.AccountMissing, payment.Status);
    }

    private PaymentRequested Request()
    {
        return new PaymentRequested(
            new MessageId(Guid.NewGuid()),
            new OrderId(Guid.NewGuid()),
            account.UserId,
            new Money(300));
    }
}
