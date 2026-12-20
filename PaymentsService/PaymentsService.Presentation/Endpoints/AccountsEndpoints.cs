using VyshMarket.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using PaymentsService.Presentation.Contracts;
using PaymentsService.UseCases.Accounts;

namespace PaymentsService.Presentation.Endpoints;

public static class AccountsEndpoints
{
    public static void MapAccountsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/accounts").WithTags("Счета");

        group.MapPost("", CreateAsync)
            .WithSummary("Создать счёт")
            .Produces(201)
            .ProducesProblem(409);

        group.MapPost("/deposits", DepositAsync)
            .WithSummary("Пополнить счёт")
            .Produces(200)
            .ProducesProblem(404);

        group.MapGet("/balance", BalanceAsync)
            .WithSummary("Получить баланс")
            .Produces(200)
            .ProducesProblem(404);
    }

    private static async Task<IResult> CreateAsync(
        [FromHeader(Name = "X-User-Id")] Guid userId,
        IAccountService service,
        CancellationToken token)
    {
        await service.CreateAsync(new UserId(userId), token);
        return Results.Created("/accounts/balance", new { userId, balance = 0m });
    }

    private static async Task<IResult> DepositAsync(
        [FromHeader(Name = "X-User-Id")] Guid userId,
        DepositBody body,
        IAccountService service,
        CancellationToken token)
    {
        var balance = await service.DepositAsync(new UserId(userId), new Money(body.Amount), token);
        return Results.Ok(new { userId, balance = balance.Value });
    }

    private static async Task<IResult> BalanceAsync(
        [FromHeader(Name = "X-User-Id")] Guid userId,
        IAccountService service,
        CancellationToken token)
    {
        var balance = await service.GetBalanceAsync(new UserId(userId), token);
        return Results.Ok(new { userId, balance = balance.Value });
    }
}
