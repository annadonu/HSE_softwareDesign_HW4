namespace VyshMarket.Contracts;

public readonly record struct OrderId
{
    public Guid Value { get; }

    [System.Text.Json.Serialization.JsonConstructor]
    public OrderId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Идентификатор не может быть пустым.");
        }

        Value = value;
    }
}
