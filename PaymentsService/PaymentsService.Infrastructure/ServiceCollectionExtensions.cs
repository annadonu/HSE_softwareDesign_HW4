using VyshMarket.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using PaymentsService.Infrastructure.Data;
using PaymentsService.UseCases.Data;
using VyshMarket.Infrastructure;
using PaymentsService.Infrastructure.Jobs;

namespace PaymentsService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMarket<PaymentsDbContext, PaymentRequested>(configuration);
        services.AddScoped<IDataContext>(provider => provider.GetRequiredService<PaymentsDbContext>());
        services.AddScoped<IMessageHandler<PaymentRequested>, PaymentInbox>();
        services.AddHostedService<InboxProcessor>();
        return services;
    }
}
