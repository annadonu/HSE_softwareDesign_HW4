using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Confluent.Kafka;
using VyshMarket.Infrastructure.Errors;
using VyshMarket.Infrastructure.Data;
using VyshMarket.Infrastructure.Jobs;
using VyshMarket.Infrastructure.Kafka;

namespace VyshMarket.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMarket<TContext, TMessage>(
        this IServiceCollection services, IConfiguration configuration)
        where TContext : MarketDbContext
        where TMessage : class
    {
        services.AddSingleton(TimeProvider.System);
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddDbContext<TContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
        services.AddScoped<MarketDbContext>(provider => provider.GetRequiredService<TContext>());

        services.AddOptions<KafkaOptions>()
            .BindConfiguration("Kafka")
            .Validate(x => !string.IsNullOrWhiteSpace(x.BootstrapServers)
                && !string.IsNullOrWhiteSpace(x.InputTopic)
                && !string.IsNullOrWhiteSpace(x.OutputTopic)
                && !string.IsNullOrWhiteSpace(x.GroupId)
                && x.PollMilliseconds > 0 && x.RetryMilliseconds > 0)
            .ValidateOnStart();

        services.AddSingleton<IProducer<string, string>>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<KafkaOptions>>().Value;
            var config = new ProducerConfig
            {
                BootstrapServers = options.BootstrapServers,
                EnableIdempotence = true,
                Acks = Acks.All,
                MessageTimeoutMs = 10000
            };

            return new ProducerBuilder<string, string>(config).Build();
        });

        services.AddHostedService<OutboxPublisher>();
        services.AddHostedService<KafkaConsumer<TMessage>>();
        return services;
    }

    public static async Task UseMarketAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<MarketDbContext>();
        await db.Database.MigrateAsync();

        app.UseExceptionHandler();
        app.UseStatusCodePages();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.MapGet("/health", () => "OK").ExcludeFromDescription();
    }
}
