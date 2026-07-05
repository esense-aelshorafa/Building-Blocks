using eSense.PlatformX.BuildingBlocks.Common.IntegrationEvents;

namespace eSense.PlatformX.BuildingBlocks.EventBus.Abstractions;

/// <summary>
/// Thread-safe, in-memory implementation of <see cref="IEventBusSubscriptionManager"/>.
/// Maps event type names to the list of handler types registered for that event.
/// </summary>
public sealed class InMemoryEventBusSubscriptionManager : IEventBusSubscriptionManager
{
    private readonly Dictionary<string, List<Type>> _handlers = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Type> _eventTypes = new(StringComparer.OrdinalIgnoreCase);
    private readonly Lock _lock = new();

    public void AddSubscription<T, THandler>()
        where T : IntegrationEvent
        where THandler : IEventHandler<T>
    {
        var eventName = GetEventName<T>();

        lock (_lock)
        {
            _eventTypes.TryAdd(eventName, typeof(T));

            if (!_handlers.TryGetValue(eventName, out var handlerList))
            {
                handlerList = [];
                _handlers[eventName] = handlerList;
            }

            var handlerType = typeof(THandler);

            if (!handlerList.Contains(handlerType))
                handlerList.Add(handlerType);
        }
    }

    public void RemoveSubscription<T, THandler>()
        where T : IntegrationEvent
        where THandler : IEventHandler<T>
    {
        var eventName = GetEventName<T>();

        lock (_lock)
        {
            if (!_handlers.TryGetValue(eventName, out var handlerList))
                return;

            handlerList.Remove(typeof(THandler));

            if (handlerList.Count == 0)
            {
                _handlers.Remove(eventName);
                _eventTypes.Remove(eventName);
            }
        }
    }

    public bool HasSubscriptionsForEvent<T>() where T : IntegrationEvent
    {
        var eventName = GetEventName<T>();

        lock (_lock)
            return _handlers.TryGetValue(eventName, out var list) && list.Count > 0;
    }

    public IEnumerable<Type> GetHandlersForEvent<T>() where T : IntegrationEvent
    {
        var eventName = GetEventName<T>();

        lock (_lock)
            return _handlers.TryGetValue(eventName, out var list)
                ? [.. list]
                : [];
    }

    public Type? GetEventTypeByName(string eventName)
    {
        lock (_lock)
            return _eventTypes.GetValueOrDefault(eventName);
    }

    public void Clear()
    {
        lock (_lock)
        {
            _handlers.Clear();
            _eventTypes.Clear();
        }
    }

    // ── helpers ──────────────────────────────────────────────────────────────

    private static string GetEventName<T>() => typeof(T).Name;
}
