using VyshMarket.Contracts;
using Xunit;
using Npgsql;
using Microsoft.EntityFrameworkCore;
using PaymentsService.Infrastructure.Data;
using PaymentsService.UseCases.Accounts;
using PaymentsService.UseCases.Payments;
using PaymentsService.Models.Payments;

namespace PaymentsService.Tests.Integration;

public sealed class PaymentTests : IAsyncLifetime
{
    private readonly string schema = $"test_{Guid.NewGuid():N}";
    private readonly UserId user = new(Guid.NewGuid());
    private readonly TimeProvider clock = TimeProvider.System;
    private readonly string connection = Environment.GetEnvironmentVariable(PostgresFactAttribute.Variable)!;

    private PaymentsDbContext Open()
    {
        var builder = new NpgsqlConnectionStringBuilder(connection)
        {
            SearchPath = schema,
            Pooling = false
        };

        var options = new DbContextOptionsBuilder<PaymentsDbContext>()
            .UseNpgsql(builder.ConnectionString)
            .Options;

        return new PaymentsDbContext(options);
    }

    public async Task InitializeAsync()
    {
        await using var db = Open();
        await ExecuteSchemaCommandAsync("CREATE SCHEMA {0}");
        await db.Database.MigrateAsync();
        await new AccountService(db, clock).CreateAsync(user, default);
    }

    public async Task DisposeAsync()
    {
        await ExecuteSchemaCommandAsync("DROP SCHEMA IF EXISTS {0} CASCADE");
    }

    private async Task ExecuteSchemaCommandAsync(string template)
    {
        await using var db = new NpgsqlConnection(connection);
        await db.OpenAsync();
        using var builder = new NpgsqlCommandBuilder();
        var sql = string.Format(template, builder.QuoteIdentifier(schema));
        await using var command = new NpgsqlCommand(sql, db);
        await command.ExecuteNonQueryAsync();
    }

    [PostgresFact]
    public async Task ConcurrentDepositsDoNotLoseUpdates()
    {
        await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => DepositAsync(5)));
        await using var db = Open();
        Assert.Equal(100m, (await db.Accounts.SingleAsync()).Balance.Value);
    }

    [PostgresFact]
    public async Task DuplicateRequestsProduceOneChargeAndOneResult()
    {
        await DepositAsync(1000);
        var request = Request(300);
        var duplicate = request with { MessageId = new MessageId(Guid.NewGuid()) };
        await Task.WhenAll(ReceiveAsync(request), ReceiveAsync(request), ReceiveAsync(duplicate));
        await Task.WhenAll(ProcessAsync(), ProcessAsync());

        await using var db = Open();
        Assert.Equal(700m, (await db.Accounts.SingleAsync()).Balance.Value);
        Assert.NotNull((await db.Inbox.SingleAsync()).ProcessedAt);
        Assert.Equal(request.OrderId, (await db.Payments.SingleAsync()).OrderId);
        Assert.Equal(request.OrderId, (await db.Outbox.SingleAsync()).OrderId);
    }

    [PostgresFact]
    public async Task ConcurrentOrdersCannotOverdrawAccount()
    {
        await DepositAsync(1000);
        await ReceiveAsync(Request(800));
        await ReceiveAsync(Request(800));
        await Task.WhenAll(ProcessAsync(), ProcessAsync());

        await using var db = Open();
        Assert.Equal(200m, (await db.Accounts.SingleAsync()).Balance.Value);
        Assert.Equal(1, await db.Payments.CountAsync(p => p.Status == PaymentStatus.Succeeded));
        Assert.Equal(1, await db.Payments.CountAsync(p => p.Status == PaymentStatus.InsufficientFunds));
        Assert.Equal(2, await db.Outbox.CountAsync());
    }

    [PostgresFact]
    public async Task RolledBackTransactionLeavesRequestAvailable()
    {
        await DepositAsync(500);
        await ReceiveAsync(Request(200));

        await using (var db = Open())
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => db.ExecuteAsync(async () =>
            {
                var request = await db.TakeNextAsync(default);
                var account = await db.LockAsync(user, default);
                account!.TryDebit(request!.Amount);
                await db.SaveChangesAsync();
                throw new InvalidOperationException();
            }, default));
        }

        await ProcessAsync();
        await using var check = Open();
        Assert.Equal(300m, (await check.Accounts.SingleAsync()).Balance.Value);
    }

    private PaymentRequested Request(decimal amount)
    {
        return new PaymentRequested(
            new MessageId(Guid.NewGuid()),
            new OrderId(Guid.NewGuid()),
            user,
            new Money(amount));
    }

    private async Task DepositAsync(decimal amount)
    {
        await using var db = Open();
        await new AccountService(db, clock).DepositAsync(user, new Money(amount), default);
    }

    private async Task ReceiveAsync(PaymentRequested request)
    {
        await using var db = Open();
        await new PaymentInbox(db, clock).HandleAsync(request, default);
    }

    private async Task ProcessAsync()
    {
        await using var db = Open();
        await new PaymentProcessor(db, clock).ProcessNextAsync(default);
    }
}
