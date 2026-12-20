namespace VyshMarket.Contracts;

public readonly record struct MessageId
{
    public Guid Value { get; }

    [System.Text.Json.Serialization.JsonConstructor]
    public MessageId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Идентификатор не может быть пустым.");
        }

        Value = value;
    }
}
