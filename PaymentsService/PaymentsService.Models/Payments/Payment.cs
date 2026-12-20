using VyshMarket.Contracts;
using PaymentsService.Models.Accounts;

namespace PaymentsService.Models.Payments;

public sealed class Payment
{
    public OrderId OrderId { get; private set; }
    public UserId UserId { get; private set; }
    public Money Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public DateTimeOffset ProcessedAt { get; private set; }

    private Payment()
    {
    }

    public Payment(PaymentRequested request, Account? account, DateTimeOffset now)
    {
        request.Amount.EnsurePositive();

        if (account != null && account.UserId != request.UserId)
        {
            throw new ArgumentException("Счёт принадлежит другому пользователю.");
        }

        OrderId = request.OrderId;
        UserId = request.UserId;
        Amount = request.Amount;
        ProcessedAt = now;
        Status = account switch
        {
            null => PaymentStatus.AccountMissing,
            _ when account.TryDebit(Amount) => PaymentStatus.Succeeded,
            _ => PaymentStatus.InsufficientFunds
        };
    }
}
