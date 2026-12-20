using VyshMarket.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VyshMarket.Infrastructure.Kafka;
using VyshMarket.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Confluent.Kafka;

namespace VyshMarket.Infrastructure.Jobs;

public sealed class OutboxPublisher(
    IServiceScopeFactory scopes,
    IOptions<KafkaOptions> settings,
    ILogger<OutboxPublisher> logger,
    TimeProvider clock,
    IProducer<string, string> producer) : PollingService(scopes, settings, logger)
{
    private readonly KafkaOptions options = settings.Value;

    protected override async Task<bool> ProcessAsync(IServiceProvider provider, CancellationToken token)
    {
        var db = provider.GetRequiredService<MarketDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync(token);
        var messages = await db.Outbox.FromSql($"""
            SELECT * FROM "Outbox"
            WHERE "PublishedAt" IS NULL AND "NextAttemptAt" <= {clock.GetUtcNow()}
            ORDER BY "NextAttemptAt" LIMIT 1 FOR UPDATE SKIP LOCKED
            """).ToListAsync(token);

        if (messages.Count == 0)
        {
            return false;
        }

        var item = messages[0];
        item.Attempts++;
        var message = new Message<string, string>
        {
            Key = item.OrderId.Value.ToString(),
            Value = item.Payload
        };

        try
        {
            await producer.ProduceAsync(options.OutputTopic, message, token);
            item.PublishedAt = clock.GetUtcNow();
            item.LastError = null;
        }
        catch (ProduceException<string, string> error)
        {
            logger.LogWarning(error, "Ошибка публикации {Id}", item.Id);
            item.LastError = error.Error.Reason;
            item.NextAttemptAt = clock.GetUtcNow().AddMilliseconds(options.RetryMilliseconds);
        }

        await db.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
        return true;
    }
}
