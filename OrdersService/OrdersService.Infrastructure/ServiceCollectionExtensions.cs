using VyshMarket.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using OrdersService.Infrastructure.Data;
using OrdersService.UseCases.Data;
using VyshMarket.Infrastructure;

namespace OrdersService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMarket<OrdersDbContext, PaymentCompleted>(configuration);
        services.AddScoped<IDataContext>(provider => provider.GetRequiredService<OrdersDbContext>());
        return services;
    }
}
