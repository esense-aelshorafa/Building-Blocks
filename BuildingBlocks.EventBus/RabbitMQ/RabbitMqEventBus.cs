using System.Text;
using System.Text.Json;
using eSense.PlatformX.BuildingBlocks.Common.IntegrationEvents;
using eSense.PlatformX.BuildingBlocks.EventBus.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace eSense.PlatformX.BuildingBlocks.EventBus.RabbitMQ;

/// <summary>
/// RabbitMQ implementation of <see cref="IEventBus"/>.
/// Publishes to a topic exchange using the event type name as the routing key,
/// and consumes from a service-specific queue.
/// </summary>
public sealed class RabbitMqEventBus : IEventBus, IAsyncDisposable
{
    private readonly RabbitMqConnection _connection;
    private readonly IEventBusSubscriptionManager _subscriptions;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RabbitMqEventBus> _logger;
    private readonly RabbitMqOptions _options;

    private IChannel? _consumerChannel;
    private readonly SemaphoreSlim _consumerLock = new(1, 1);

    public RabbitMqEventBus(
        RabbitMqConnection connection,
        IEventBusSubscriptionManager subscriptions,
        IServiceProvider serviceProvider,
        IOptions<RabbitMqOptions> options,
        ILogger<RabbitMqEventBus> logger)
    {
        _connection = connection;
        _subscriptions = subscriptions;
        _serviceProvider = serviceProvider;
        _options = options.Value;
        _logger = logger;
    }

    // ── IEventBus ─────────────────────────────────────────────────────────────

    public async Task PublishAsync<T>(T @event, CancellationToken ct = default)
        where T : IntegrationEvent
    {
        var eventName = typeof(T).Name;
        var body = JsonSerializer.SerializeToUtf8Bytes(@event);

        for (var attempt = 1; attempt <= _options.RetryCount; attempt++)
        {
            try
            {
                await using var channel = await _connection.CreateChannelAsync(ct);

                await channel.ExchangeDeclareAsync(
                    exchange: _options.ExchangeName,
                    type: ExchangeType.Topic,
                    durable: true,
                    autoDelete: false,
                    arguments: null,
                    cancellationToken: ct);

                var props = new BasicProperties
                {
                    DeliveryMode = DeliveryModes.Persistent,
                    ContentType = "application/json",
                    MessageId = @event.Id.ToString(),
                    Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds()),
                };

                await channel.BasicPublishAsync(
                    exchange: _options.ExchangeName,
                    routingKey: eventName,
                    mandatory: false,
                    basicProperties: props,
                    body: body,
                    cancellationToken: ct);

                _logger.LogDebug("RabbitMQ: published {EventName} ({EventId})", eventName, @event.Id);
                return;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "RabbitMQ: publish attempt {Attempt}/{Max} failed for {EventName}",
                    attempt, _options.RetryCount, eventName);

                if (attempt == _options.RetryCount) throw;
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)), ct);
            }
        }
    }

    // ── Subscription management ───────────────────────────────────────────────

    /// <summary>
    /// Registers a handler and binds the service queue to the exchange.
    /// Call once at startup for each event the service cares about.
    /// </summary>
    public async Task SubscribeAsync<T, THandler>(CancellationToken ct = default)
        where T : IntegrationEvent
        where THandler : IEventHandler<T>
    {
        var eventName = typeof(T).Name;
        _subscriptions.AddSubscription<T, THandler>();

        await EnsureConsumerChannelAsync(ct);
        await _consumerChannel!.QueueBindAsync(
            queue: _options.QueueName,
            exchange: _options.ExchangeName,
            routingKey: eventName,
            arguments: null,
            cancellationToken: ct);

        _logger.LogInformation("RabbitMQ: subscribed {Handler} to {EventName}", typeof(THandler).Name, eventName);
    }

    // ── Consumer channel setup ────────────────────────────────────────────────

    private async Task EnsureConsumerChannelAsync(CancellationToken ct)
    {
        await _consumerLock.WaitAsync(ct);
        try
        {
            if (_consumerChannel is { IsOpen: true }) return;

            _consumerChannel = await _connection.CreateChannelAsync(ct);

            await _consumerChannel.ExchangeDeclareAsync(
                exchange: _options.ExchangeName,
                type: ExchangeType.Topic,
                durable: true,
                autoDelete: false,
                arguments: null,
                cancellationToken: ct);

            var dlxArgs = new Dictionary<string, object?>
            {
                { "x-dead-letter-exchange", $"{_options.ExchangeName}.dlx" },
            };

            await _consumerChannel.QueueDeclareAsync(
                queue: _options.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: dlxArgs,
                cancellationToken: ct);

            await _consumerChannel.BasicQosAsync(
                prefetchSize: 0,
                prefetchCount: 10,
                global: false,
                cancellationToken: ct);

            var consumer = new AsyncEventingBasicConsumer(_consumerChannel);
            consumer.ReceivedAsync += OnMessageReceivedAsync;

            await _consumerChannel.BasicConsumeAsync(
                queue: _options.QueueName,
                autoAck: false,
                consumer: consumer,
                cancellationToken: ct);

            _consumerChannel.ChannelShutdownAsync += OnConsumerChannelShutdownAsync;
        }
        finally
        {
            _consumerLock.Release();
        }
    }

    // ── Message handling ──────────────────────────────────────────────────────

    private async Task OnMessageReceivedAsync(object sender, BasicDeliverEventArgs args)
    {
        var eventName = args.RoutingKey;
        var body = args.Body.ToArray();

        try
        {
            await ProcessMessageAsync(eventName, body);
            await _consumerChannel!.BasicAckAsync(args.DeliveryTag, multiple: false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "RabbitMQ: error processing message for event {EventName}. Dead-lettering.", eventName);
            // Reject without requeue → routed to DLX if configured
            await _consumerChannel!.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: false);
        }
    }

    private async Task ProcessMessageAsync(string eventName, byte[] body)
    {
        var eventType = _subscriptions.GetEventTypeByName(eventName);
        if (eventType is null)
        {
            _logger.LogDebug("RabbitMQ: no handler registered for routing key '{EventName}' — skipping.", eventName);
            return;
        }

        var integrationEvent = JsonSerializer.Deserialize(body, eventType) as IntegrationEvent;
        if (integrationEvent is null)
        {
            _logger.LogWarning("RabbitMQ: could not deserialize event '{EventName}'", eventName);
            return;
        }

        // Resolve handler types via reflection on the generic method
        var getHandlers = typeof(IEventBusSubscriptionManager)
            .GetMethod(nameof(IEventBusSubscriptionManager.GetHandlersForEvent))!
            .MakeGenericMethod(eventType);

        var handlerTypes = (IEnumerable<Type>)getHandlers.Invoke(_subscriptions, null)!;

        await using var scope = _serviceProvider.CreateAsyncScope();

        foreach (var handlerType in handlerTypes)
        {
            var handler = scope.ServiceProvider.GetService(handlerType);
            if (handler is null)
            {
                _logger.LogWarning("RabbitMQ: handler {Handler} is not registered in DI", handlerType.Name);
                continue;
            }

            // Invoke HandleAsync via the closed-generic IEventHandler<T>
            var concreteHandlerType = typeof(IEventHandler<>).MakeGenericType(eventType);
            var handleMethod = concreteHandlerType.GetMethod(nameof(IEventHandler<IntegrationEvent>.HandleAsync))!;
            await (Task)handleMethod.Invoke(handler, [integrationEvent, CancellationToken.None])!;
        }
    }

    // ── Channel shutdown ──────────────────────────────────────────────────────

    private Task OnConsumerChannelShutdownAsync(object sender, ShutdownEventArgs args)
    {
        _logger.LogWarning("RabbitMQ: consumer channel shut down ({Reason}). Will recreate on next subscription.", args.ReplyText);
        _consumerChannel = null;
        return Task.CompletedTask;
    }

    // ── IAsyncDisposable ──────────────────────────────────────────────────────

    public async ValueTask DisposeAsync()
    {
        _consumerLock.Dispose();

        if (_consumerChannel is not null)
        {
            await _consumerChannel.DisposeAsync();
            _consumerChannel = null;
        }
    }
}
