using VyshMarket.Contracts;
using System.Text.Json;

namespace VyshMarket.Infrastructure.Data;

public sealed class OutboxMessage
{
    public MessageId Id { get; private set; }
    public OrderId OrderId { get; private set; }
    public string Payload { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? PublishedAt { get; set; }
    public DateTimeOffset NextAttemptAt { get; set; }
    public int Attempts { get; set; }
    public string? LastError { get; set; }

    private OutboxMessage()
    {
    }

    public OutboxMessage(MessageId id, OrderId orderId, object message, DateTimeOffset createdAt)
    {
        Id = id;
        OrderId = orderId;
        Payload = JsonSerializer.Serialize(message);
        CreatedAt = createdAt;
        NextAttemptAt = createdAt;
    }
}
