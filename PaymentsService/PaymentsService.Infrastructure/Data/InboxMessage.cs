using VyshMarket.Contracts;

namespace PaymentsService.Infrastructure.Data;

public sealed class InboxMessage
{
    public MessageId Id { get; private set; }
    public OrderId OrderId { get; private set; }
    public UserId UserId { get; private set; }
    public Money Amount { get; private set; }
    public DateTimeOffset ReceivedAt { get; private set; }
    public DateTimeOffset? ProcessedAt { get; set; }
}
