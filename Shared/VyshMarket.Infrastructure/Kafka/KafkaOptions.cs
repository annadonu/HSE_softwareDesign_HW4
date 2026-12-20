namespace VyshMarket.Infrastructure.Kafka;

public sealed class KafkaOptions
{
    public required string BootstrapServers { get; init; }
    public required string InputTopic { get; init; }
    public required string OutputTopic { get; init; }
    public required string GroupId { get; init; }
    public int PollMilliseconds { get; init; } = 500;
    public int RetryMilliseconds { get; init; } = 2000;
}
