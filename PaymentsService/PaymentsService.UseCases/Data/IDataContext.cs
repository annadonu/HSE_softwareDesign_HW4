using VyshMarket.Contracts;
using PaymentsService.Models.Accounts;
using PaymentsService.Models.Payments;

namespace PaymentsService.UseCases.Data;

public interface IDataContext
{
    Task CreateAsync(Account account, CancellationToken token);
    Task<Account?> FindAsync(UserId user, CancellationToken token);
    Task<Account?> LockAsync(UserId user, CancellationToken token);
    Task ExecuteAsync(Func<Task> action, CancellationToken token);
    Task<PaymentRequested?> TakeNextAsync(CancellationToken token);
    void Complete(Payment payment, PaymentCompleted result);
}
