namespace eSense.PlatformX.BuildingBlocks.EventBus.RabbitMQ;

public sealed class RabbitMqOptions
{
    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";

    /// <summary>Fanout/topic exchange shared by all services.</summary>
    public string ExchangeName { get; set; } = "platformx_event_bus";

    /// <summary>Service-specific queue name. Must be set per service.</summary>
    public string QueueName { get; set; } = string.Empty;

    /// <summary>Number of publish/consume retry attempts on transient failure.</summary>
    public int RetryCount { get; set; } = 3;
}
