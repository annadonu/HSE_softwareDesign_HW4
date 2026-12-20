using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VyshMarket.Infrastructure.Kafka;
using VyshMarket.Infrastructure.Jobs;
using PaymentsService.UseCases.Payments;

namespace PaymentsService.Infrastructure.Jobs;

public sealed class InboxProcessor(
    IServiceScopeFactory scopes,
    IOptions<KafkaOptions> settings,
    ILogger<InboxProcessor> logger) : PollingService(scopes, settings, logger)
{
    protected override Task<bool> ProcessAsync(IServiceProvider provider, CancellationToken token)
    {
        var processor = provider.GetRequiredService<IPaymentProcessor>();
        return processor.ProcessNextAsync(token);
    }
}
