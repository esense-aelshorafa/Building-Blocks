using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

namespace eSense.PlatformX.BuildingBlocks.Observability.Logging;

/// <summary>
/// Serilog <see cref="ILogEventEnricher"/> that adds a <c>CorrelationId</c> property
/// to every log event by reading the value that <see cref="CorrelationIdMiddleware"/>
/// stored in <see cref="HttpContext.Items"/>.
/// </summary>
public sealed class CorrelationIdEnricher : ILogEventEnricher
{
    private const string HeaderName = "X-Correlation-Id";
    private const string PropertyName = "CorrelationId";

    private readonly IHttpContextAccessor _httpContextAccessor;

    public CorrelationIdEnricher(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <inheritdoc />
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var correlationId = _httpContextAccessor.HttpContext?.Items[HeaderName]?.ToString()
                            ?? "N/A";

        var property = propertyFactory.CreateProperty(PropertyName, correlationId);
        logEvent.AddOrUpdateProperty(property);
    }
}
