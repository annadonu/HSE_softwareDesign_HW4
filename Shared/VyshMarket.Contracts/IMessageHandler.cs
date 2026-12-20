namespace VyshMarket.Contracts;

public interface IMessageHandler<in T>
{
    Task HandleAsync(T message, CancellationToken token);
}
