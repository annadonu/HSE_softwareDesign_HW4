using VyshMarket.Contracts;
using Microsoft.Extensions.DependencyInjection;
using OrdersService.UseCases.Orders;
using OrdersService.UseCases.Payments;

namespace OrdersService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IMessageHandler<PaymentCompleted>, PaymentResultHandler>();
        return services;
    }
}
