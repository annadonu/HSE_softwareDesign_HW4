using VyshMarket.Contracts;

namespace PaymentsService.Models.Accounts;

public sealed class Account(UserId userId, DateTimeOffset createdAt)
{
    public UserId UserId { get; private set; } = userId;
    public DateTimeOffset CreatedAt { get; private set; } = createdAt;
    public Money Balance { get; private set; }

    public void Deposit(Money amount)
    {
        amount.EnsurePositive();
        Balance = new Money(Balance.Value + amount.Value);
    }

    public bool TryDebit(Money amount)
    {
        amount.EnsurePositive();

        if (Balance.Value < amount.Value)
        {
            return false;
        }

        Balance = new Money(Balance.Value - amount.Value);
        return true;
    }
}
