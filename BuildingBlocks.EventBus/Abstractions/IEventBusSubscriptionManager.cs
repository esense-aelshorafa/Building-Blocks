using eSense.PlatformX.BuildingBlocks.Common.IntegrationEvents;

namespace eSense.PlatformX.BuildingBlocks.EventBus.Abstractions;

public interface IEventBusSubscriptionManager
{
    void AddSubscription<T, THandler>()
        where T : IntegrationEvent
        where THandler : IEventHandler<T>;

    void RemoveSubscription<T, THandler>()
        where T : IntegrationEvent
        where THandler : IEventHandler<T>;

    bool HasSubscriptionsForEvent<T>() where T : IntegrationEvent;

    IEnumerable<Type> GetHandlersForEvent<T>() where T : IntegrationEvent;

    Type? GetEventTypeByName(string eventName);

    void Clear();
}
