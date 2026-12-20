namespace VyshMarket.Contracts;

public sealed record PaymentRequested(
    MessageId MessageId,
    OrderId OrderId,
    UserId UserId,
    Money Amount);
