using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;

namespace eSense.PlatformX.BuildingBlocks.EventBus.RabbitMQ;

/// <summary>
/// Manages a single persistent <see cref="IConnection"/> to RabbitMQ.
/// Auto-reconnects on connection failures and exposes <see cref="CreateChannelAsync"/>.
/// </summary>
public sealed class RabbitMqConnection : IDisposable
{
    private readonly ConnectionFactory _factory;
    private readonly ILogger<RabbitMqConnection> _logger;
    private readonly int _retryCount;

    private IConnection? _connection;
    private bool _disposed;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public RabbitMqConnection(IOptions<RabbitMqOptions> options, ILogger<RabbitMqConnection> logger)
    {
        var opt = options.Value;
        _logger = logger;
        _retryCount = opt.RetryCount;

        _factory = new ConnectionFactory
        {
            HostName = opt.HostName,
            Port = opt.Port,
            UserName = opt.UserName,
            Password = opt.Password,
            VirtualHost = opt.VirtualHost,
            RequestedConnectionTimeout = TimeSpan.FromSeconds(5),
            SocketReadTimeout = TimeSpan.FromSeconds(5),
            SocketWriteTimeout = TimeSpan.FromSeconds(5),
        };
    }

    public bool IsConnected => _connection is { IsOpen: true } && !_disposed;

    /// <summary>Returns an open channel, reconnecting first if necessary.</summary>
    public async ValueTask<IChannel> CreateChannelAsync(CancellationToken ct = default)
    {
        await EnsureConnectedAsync(ct);
        return await _connection!.CreateChannelAsync(cancellationToken: ct);
    }

    public async Task EnsureConnectedAsync(CancellationToken ct = default)
    {
        if (IsConnected) return;

        await _semaphore.WaitAsync(ct);
        try
        {
            if (IsConnected) return;

            for (var attempt = 1; attempt <= _retryCount; attempt++)
            {
                try
                {
                    _logger.LogInformation("RabbitMQ: connecting (attempt {Attempt}/{Max})…", attempt, _retryCount);
                    _connection = await _factory.CreateConnectionAsync(ct);
                    _connection.ConnectionShutdownAsync += OnConnectionShutdownAsync;
                    _connection.CallbackExceptionAsync += OnCallbackExceptionAsync;
                    _logger.LogInformation("RabbitMQ: connected to {Host}:{Port}", _factory.HostName, _factory.Port);
                    return;
                }
                catch (BrokerUnreachableException ex)
                {
                    _logger.LogWarning(ex, "RabbitMQ: broker unreachable on attempt {Attempt}", attempt);
                    if (attempt == _retryCount) throw;
                    await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)), ct);
                }
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    // ── event handlers ────────────────────────────────────────────────────────

    private Task OnConnectionShutdownAsync(object sender, ShutdownEventArgs args)
    {
        if (_disposed) return Task.CompletedTask;
        _logger.LogWarning("RabbitMQ connection shutdown: {Reason}. Will reconnect on next use.", args.ReplyText);
        _connection = null;
        return Task.CompletedTask;
    }

    private Task OnCallbackExceptionAsync(object sender, CallbackExceptionEventArgs args)
    {
        _logger.LogError(args.Exception, "RabbitMQ callback exception.");
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        try { _connection?.Dispose(); }
        catch (Exception ex) { _logger.LogError(ex, "Error disposing RabbitMQ connection."); }

        _semaphore.Dispose();
    }
}
