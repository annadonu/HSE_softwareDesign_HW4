using Microsoft.Extensions.DependencyInjection;
using PaymentsService.UseCases.Accounts;
using PaymentsService.UseCases.Payments;

namespace PaymentsService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IPaymentProcessor, PaymentProcessor>();
        return services;
    }
}
