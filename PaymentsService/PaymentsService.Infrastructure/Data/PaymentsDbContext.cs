using VyshMarket.Contracts;
using Microsoft.EntityFrameworkCore;
using VyshMarket.Infrastructure.Data;
using PaymentsService.UseCases.Data;
using PaymentsService.Models.Accounts;
using PaymentsService.Models.Payments;

namespace PaymentsService.Infrastructure.Data;

public sealed class PaymentsDbContext(DbContextOptions<PaymentsDbContext> options)
    : MarketDbContext(options), IDataContext
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<InboxMessage> Inbox => Set<InboxMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        var account = builder.Entity<Account>();
        account.ToTable("Accounts", t => t.HasCheckConstraint("NonnegativeBalance", "\"Balance\" >= 0"));
        account.HasKey(x => x.UserId);
        account.Property(x => x.UserId).HasConversion(x => x.Value, x => new UserId(x));
        account.Property(x => x.Balance).HasConversion(x => x.Value, x => new Money(x)).HasPrecision(18, 2);

        var payment = builder.Entity<Payment>();
        payment.ToTable("Payments");
        payment.HasKey(x => x.OrderId);
        payment.Property(x => x.OrderId).HasConversion(x => x.Value, x => new OrderId(x));
        payment.Property(x => x.UserId).HasConversion(x => x.Value, x => new UserId(x));
        payment.Property(x => x.Amount).HasConversion(x => x.Value, x => new Money(x)).HasPrecision(18, 2);
        payment.Property(x => x.Status).HasConversion<string>();

        var inbox = builder.Entity<InboxMessage>();
        inbox.ToTable("Inbox");
        inbox.HasKey(x => x.Id);
        inbox.HasIndex(x => x.OrderId).IsUnique();
        inbox.HasIndex(x => x.ReceivedAt).HasFilter("\"ProcessedAt\" IS NULL");
        inbox.Property(x => x.Id).HasConversion(x => x.Value, x => new MessageId(x));
        inbox.Property(x => x.OrderId).HasConversion(x => x.Value, x => new OrderId(x));
        inbox.Property(x => x.UserId).HasConversion(x => x.Value, x => new UserId(x));
        inbox.Property(x => x.Amount).HasConversion(x => x.Value, x => new Money(x)).HasPrecision(18, 2);
    }

    public async Task CreateAsync(Account account, CancellationToken token)
    {
        var rows = await Database.ExecuteSqlAsync($"""
            INSERT INTO "Accounts" ("UserId", "Balance", "CreatedAt")
            VALUES ({account.UserId.Value}, {account.Balance.Value}, {account.CreatedAt})
            ON CONFLICT ("UserId") DO NOTHING
            """, token);

        if (rows == 0)
        {
            throw new ConflictException("Счёт уже существует.");
        }
    }

    public Task<Account?> FindAsync(UserId user, CancellationToken token)
    {
        return Accounts.AsNoTracking().SingleOrDefaultAsync(x => x.UserId == user, token);
    }

    public async Task<Account?> LockAsync(UserId user, CancellationToken token)
    {
        var accounts = await Accounts.FromSql($"""
            SELECT * FROM "Accounts" WHERE "UserId" = {user.Value} FOR UPDATE
            """).ToListAsync(token);

        return accounts.SingleOrDefault();
    }

    public async Task ExecuteAsync(Func<Task> action, CancellationToken token)
    {
        await using var transaction = await Database.BeginTransactionAsync(token);
        await action();
        await SaveChangesAsync(token);
        await transaction.CommitAsync(token);
    }

    public async Task<PaymentRequested?> TakeNextAsync(CancellationToken token)
    {
        var messages = await Inbox.FromSqlRaw("""
            SELECT * FROM "Inbox" WHERE "ProcessedAt" IS NULL
            ORDER BY "ReceivedAt" LIMIT 1 FOR UPDATE SKIP LOCKED
            """).ToListAsync(token);

        var item = messages.SingleOrDefault();
        return item == null
            ? null
            : new PaymentRequested(item.Id, item.OrderId, item.UserId, item.Amount);
    }

    public void Complete(Payment payment, PaymentCompleted result)
    {
        var item = Inbox.Local.Single(x => x.OrderId == payment.OrderId);
        item.ProcessedAt = payment.ProcessedAt;

        Payments.Add(payment);
        Outbox.Add(new OutboxMessage(result.MessageId, payment.OrderId, result, payment.ProcessedAt));
    }
}
