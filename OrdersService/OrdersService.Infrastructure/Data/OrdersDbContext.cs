using VyshMarket.Contracts;
using Microsoft.EntityFrameworkCore;
using VyshMarket.Infrastructure.Data;
using OrdersService.UseCases.Data;
using OrdersService.Models.Orders;

namespace OrdersService.Infrastructure.Data;

public sealed class OrdersDbContext(DbContextOptions<OrdersDbContext> options)
    : MarketDbContext(options), IDataContext
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        var order = builder.Entity<Order>();
        order.ToTable("Orders", t => t.HasCheckConstraint("PositiveAmount", "\"Amount\" > 0"));
        order.HasKey(x => x.Id);
        order.HasIndex(x => new { x.UserId, x.CreatedAt });
        order.Property(x => x.Id).HasConversion(x => x.Value, x => new OrderId(x));
        order.Property(x => x.UserId).HasConversion(x => x.Value, x => new UserId(x));
        order.Property(x => x.Amount).HasConversion(x => x.Value, x => new Money(x)).HasPrecision(18, 2);
        order.Property(x => x.Status).HasConversion<string>().IsConcurrencyToken();
        order.Property(x => x.Description)
            .HasConversion(x => x.Value, x => new OrderDescription(x))
            .HasMaxLength(OrderDescription.Limit);
    }

    public void Add(Order order, PaymentRequested message)
    {
        Orders.Add(order);
        Outbox.Add(new OutboxMessage(message.MessageId, order.Id, message, order.CreatedAt));
    }

    public Task<Order?> FindAsync(OrderId id, CancellationToken token)
    {
        return Orders.SingleOrDefaultAsync(x => x.Id == id, token);
    }

    public async Task<IReadOnlyList<Order>> ListAsync(UserId userId, CancellationToken token)
    {
        return await Orders.AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(token);
    }

    public Task SaveAsync(CancellationToken token)
    {
        return SaveChangesAsync(token);
    }
}
