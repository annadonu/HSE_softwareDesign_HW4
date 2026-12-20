namespace OrdersService.Models.Orders;

public sealed record OrderDescription
{
    public const int Limit = 1000;

    public string Value { get; }

    public OrderDescription(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > Limit || value.Contains('\0'))
        {
            throw new ArgumentException($"Описание должно содержать от 1 до {Limit} символов.");
        }

        Value = value.Trim();
    }
}
