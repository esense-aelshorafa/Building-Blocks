using eSense.PlatformX.BuildingBlocks.EventBus.Abstractions;
using eSense.PlatformX.BuildingBlocks.EventBus.RabbitMQ;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace eSense.PlatformX.BuildingBlocks.EventBus.Extensions;

public static class HostExtensions
{
    /// <summary>
    /// Configures event bus subscriptions at Worker/host startup.
    /// Use this to call <see cref="RabbitMqEventBus.SubscribeAsync{T,THandler}"/>
    /// for every integration event the service wants to consume.
    /// </summary>
    /// <example>
    /// app.UseEventBusSubscriptions(async bus =>
    /// {
    ///     var rabbitBus = (RabbitMqEventBus)bus;
    ///     await rabbitBus.SubscribeAsync&lt;TaskCreatedEvent, SendNotificationOnTaskCreatedHandler&gt;();
    /// });
    /// </example>
    public static IHost UseEventBusSubscriptions(
        this IHost host,
        Action<IEventBus> configure)
    {
        var bus = host.Services.GetRequiredService<IEventBus>();
        configure(bus);
        return host;
    }

    /// <summary>
    /// Async overload of <see cref="UseEventBusSubscriptions(IHost, Action{IEventBus})"/>.
    /// </summary>
    public static async Task<IHost> UseEventBusSubscriptionsAsync(
        this IHost host,
        Func<IEventBus, Task> configure)
    {
        var bus = host.Services.GetRequiredService<IEventBus>();
        await configure(bus);
        return host;
    }
}
