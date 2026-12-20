namespace OrdersService.Presentation.Contracts;

public sealed record CreateOrderBody(decimal Amount, string Description);
