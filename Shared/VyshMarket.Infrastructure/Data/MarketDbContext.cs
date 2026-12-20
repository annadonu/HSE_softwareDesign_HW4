using VyshMarket.Contracts;
using Microsoft.EntityFrameworkCore;

namespace VyshMarket.Infrastructure.Data;

public abstract class MarketDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<OutboxMessage> Outbox => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        var message = builder.Entity<OutboxMessage>();
        message.ToTable("Outbox");
        message.HasKey(x => x.Id);
        message.Property(x => x.Id).HasConversion(x => x.Value, x => new MessageId(x));
        message.Property(x => x.OrderId).HasConversion(x => x.Value, x => new OrderId(x));
        message.Property(x => x.Payload).HasColumnType("jsonb");
        message.HasIndex(x => x.NextAttemptAt).HasFilter("\"PublishedAt\" IS NULL");
    }
}
