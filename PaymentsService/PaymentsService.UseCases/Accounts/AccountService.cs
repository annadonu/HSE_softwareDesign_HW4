using VyshMarket.Contracts;
using PaymentsService.Models.Accounts;
using PaymentsService.UseCases.Data;

namespace PaymentsService.UseCases.Accounts;

public sealed class AccountService(IDataContext data, TimeProvider clock) : IAccountService
{
    public Task CreateAsync(UserId user, CancellationToken token)
    {
        return data.CreateAsync(new Account(user, clock.GetUtcNow()), token);
    }

    public async Task<Money> DepositAsync(UserId user, Money amount, CancellationToken token)
    {
        Money balance = default;

        await data.ExecuteAsync(async () =>
        {
            var account = await data.LockAsync(user, token)
                ?? throw new NotFoundException("Счёт не найден.");

            account.Deposit(amount);
            balance = account.Balance;
        }, token);

        return balance;
    }

    public async Task<Money> GetBalanceAsync(UserId user, CancellationToken token)
    {
        var account = await data.FindAsync(user, token)
            ?? throw new NotFoundException("Счёт не найден.");

        return account.Balance;
    }
}
