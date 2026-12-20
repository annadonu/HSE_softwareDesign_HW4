namespace VyshMarket.Contracts;

public readonly record struct Money
{
    public const decimal Maximum = 9999999999999999.99m;

    public decimal Value { get; }

    [System.Text.Json.Serialization.JsonConstructor]
    public Money(decimal value)
    {
        if (value < 0 || value > Maximum || decimal.Round(value, 2) != value)
        {
            throw new ArgumentException($"Сумма должна быть от 0 до {Maximum} с точностью до копеек.");
        }

        Value = value;
    }

    public void EnsurePositive()
    {
        if (Value <= 0)
        {
            throw new ArgumentException("Сумма должна быть положительной.");
        }
    }
}
