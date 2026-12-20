using VyshMarket.Contracts;

namespace PaymentsService.UseCases.Accounts;

public interface IAccountService
{
    Task CreateAsync(UserId user, CancellationToken token);
    Task<Money> DepositAsync(UserId user, Money amount, CancellationToken token);
    Task<Money> GetBalanceAsync(UserId user, CancellationToken token);
}
