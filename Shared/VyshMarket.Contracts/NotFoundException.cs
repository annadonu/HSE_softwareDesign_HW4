namespace VyshMarket.Contracts;

public sealed class NotFoundException(string message) : Exception(message);
