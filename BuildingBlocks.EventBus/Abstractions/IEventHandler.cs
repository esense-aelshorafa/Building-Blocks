using eSense.PlatformX.BuildingBlocks.Common.IntegrationEvents;

namespace eSense.PlatformX.BuildingBlocks.EventBus.Abstractions;

public interface IEventHandler<in T> where T : IntegrationEvent
{
    Task HandleAsync(T @event, CancellationToken ct = default);
}
