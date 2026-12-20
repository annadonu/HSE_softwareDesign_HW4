namespace VyshMarket.Contracts;

public sealed record PaymentCompleted(
    MessageId MessageId,
    OrderId OrderId,
    bool IsSuccessful,
    string? FailureReason);
