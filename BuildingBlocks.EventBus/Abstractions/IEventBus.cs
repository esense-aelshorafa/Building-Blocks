using eSense.PlatformX.BuildingBlocks.Common.IntegrationEvents;

namespace eSense.PlatformX.BuildingBlocks.EventBus.Abstractions;

public interface IEventBus
{
    Task PublishAsync<T>(T @event, CancellationToken ct = default) where T : IntegrationEvent;
}
