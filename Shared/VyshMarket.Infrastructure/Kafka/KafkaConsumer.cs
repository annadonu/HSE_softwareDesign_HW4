using VyshMarket.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Confluent.Kafka;
using System.Text.Json;

namespace VyshMarket.Infrastructure.Kafka;

public sealed class KafkaConsumer<T>(
    IServiceScopeFactory scopes,
    IOptions<KafkaOptions> settings,
    ILogger<KafkaConsumer<T>> logger) : BackgroundService where T : class
{
    private readonly KafkaOptions options = settings.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = options.BootstrapServers,
            GroupId = options.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            EnableAutoOffsetStore = false
        };

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeAsync(config, stoppingToken);
            }
            catch (Exception error) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(error, "Ошибка чтения {Topic}. Повтор с сохранённого offset", options.InputTopic);
                await Task.Delay(options.RetryMilliseconds, stoppingToken);
            }
        }
    }

    private async Task ConsumeAsync(ConsumerConfig config, CancellationToken token)
    {
        using var consumer = new ConsumerBuilder<string, string>(config).Build();
        consumer.Subscribe(options.InputTopic);

        try
        {
            while (!token.IsCancellationRequested)
            {
                var record = consumer.Consume(token);
                var message = JsonSerializer.Deserialize<T>(record.Message.Value)
                    ?? throw new JsonException("Получено пустое сообщение.");

                await using var scope = scopes.CreateAsyncScope();
                var handler = scope.ServiceProvider.GetRequiredService<IMessageHandler<T>>();
                await handler.HandleAsync(message, token);
                consumer.Commit(record);
            }
        }
        finally
        {
            consumer.Close();
        }
    }
}
