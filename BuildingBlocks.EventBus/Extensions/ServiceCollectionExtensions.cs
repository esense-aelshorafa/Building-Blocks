using eSense.PlatformX.BuildingBlocks.EventBus.Abstractions;
using eSense.PlatformX.BuildingBlocks.EventBus.RabbitMQ;
using Microsoft.Extensions.DependencyInjection;

namespace eSense.PlatformX.BuildingBlocks.EventBus.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers RabbitMQ event bus services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Action to configure <see cref="RabbitMqOptions"/>.</param>
    public static IServiceCollection AddRabbitMqEventBus(
        this IServiceCollection services,
        Action<RabbitMqOptions> configure)
    {
        services.Configure(configure);

        services.AddSingleton<RabbitMqConnection>();
        services.AddSingleton<IEventBusSubscriptionManager, InMemoryEventBusSubscriptionManager>();
        services.AddSingleton<RabbitMqEventBus>();
        services.AddSingleton<IEventBus>(sp => sp.GetRequiredService<RabbitMqEventBus>());

        return services;
    }
}
