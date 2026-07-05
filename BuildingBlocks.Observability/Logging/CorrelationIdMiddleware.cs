using Microsoft.AspNetCore.Http;
using Serilog.Context;

namespace eSense.PlatformX.BuildingBlocks.Observability.Logging;

/// <summary>
/// ASP.NET Core middleware that propagates a correlation ID through the request pipeline.
/// <list type="bullet">
///   <item>Reads <c>X-Correlation-Id</c> from the incoming request header.</item>
///   <item>Generates a new <see cref="Guid"/> when the header is absent.</item>
///   <item>Echoes the value back on the response as <c>X-Correlation-Id</c>.</item>
///   <item>Pushes the value into Serilog's <see cref="LogContext"/> so every log
///         event written during the request carries a <c>CorrelationId</c> property.</item>
/// </list>
/// </summary>
public sealed class CorrelationIdMiddleware
{
    private const string HeaderName = "X-Correlation-Id";

    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers.TryGetValue(HeaderName, out var incoming)
                            && !string.IsNullOrWhiteSpace(incoming)
            ? incoming.ToString()
            : Guid.NewGuid().ToString();

        // Store on Items so other middleware / handlers can read it without re-parsing headers.
        context.Items[HeaderName] = correlationId;

        // Echo back to caller.
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        // Push into Serilog LogContext for the duration of this request.
        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await _next(context);
        }
    }
}
