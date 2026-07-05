namespace eSense.PlatformX.BuildingBlocks.Common.Events;

/// <summary>
/// Dispatches domain events after successful persistence.
/// </summary>
public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default);
}
