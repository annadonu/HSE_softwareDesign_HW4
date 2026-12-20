namespace VyshMarket.Contracts;

public sealed class ConflictException(string message) : Exception(message);
