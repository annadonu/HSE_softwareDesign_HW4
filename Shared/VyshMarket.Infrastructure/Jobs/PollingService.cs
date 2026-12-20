using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VyshMarket.Infrastructure.Kafka;

namespace VyshMarket.Infrastructure.Jobs;

public abstract class PollingService(
    IServiceScopeFactory scopes,
    IOptions<KafkaOptions> settings,
    ILogger logger) : BackgroundService
{
    protected abstract Task<bool> ProcessAsync(IServiceProvider provider, CancellationToken token);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = settings.Value.PollMilliseconds;

            try
            {
                await using var scope = scopes.CreateAsyncScope();
                if (await ProcessAsync(scope.ServiceProvider, stoppingToken))
                {
                    continue;
                }
            }
            catch (Exception error) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(error, "Не удалось выполнить фоновую операцию");
                delay = settings.Value.RetryMilliseconds;
            }

            await Task.Delay(delay, stoppingToken);
        }
    }
}
