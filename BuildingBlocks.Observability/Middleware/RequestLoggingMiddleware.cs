using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using eSense.PlatformX.BuildingBlocks.Observability.Logging;

namespace eSense.PlatformX.BuildingBlocks.Observability.Middleware;

/// <summary>
/// ASP.NET Core middleware that emits a structured log entry for every HTTP request.
/// <para>
/// Each log event includes:
/// <list type="bullet">
///   <item>HTTP method and path</item>
///   <item>Response status code</item>
///   <item>Elapsed duration (milliseconds)</item>
///   <item><c>X-Correlation-Id</c> header value</item>
///   <item><c>X-Tenant-Id</c> header value (forwarded by <c>TenantPropagationMiddleware</c>)</item>
/// </list>
/// </para>
/// <para>
/// Request body logging is intentionally omitted for all paths that start with any
/// entry in <see cref="LoggingOptions.SensitivePaths"/> (e.g. <c>/api/identity/auth</c>).
/// </para>
/// </summary>
public sealed class RequestLoggingMiddleware
{
    private const string CorrelationHeader = "X-Correlation-Id";
    private const string TenantHeader      = "X-Tenant-Id";

    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    private readonly string[] _sensitivePaths;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger,
        LoggingOptions options)
    {
        _next           = next;
        _logger         = logger;
        _sensitivePaths = options.SensitivePaths;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();

        await _next(context);

        sw.Stop();

        var request       = context.Request;
        var response      = context.Response;
        var correlationId = context.Items[CorrelationHeader]?.ToString()
                            ?? request.Headers[CorrelationHeader].FirstOrDefault()
                            ?? "N/A";
        var tenantId      = request.Headers[TenantHeader].FirstOrDefault() ?? "N/A";
        var isSensitive   = IsSensitivePath(request.Path);

        _logger.LogInformation(
            "HTTP {Method} {Path}{QueryString} responded {StatusCode} in {ElapsedMs}ms | " +
            "CorrelationId={CorrelationId} TenantId={TenantId} Sensitive={IsSensitive}",
            request.Method,
            request.Path,
            request.QueryString,
            response.StatusCode,
            sw.ElapsedMilliseconds,
            correlationId,
            tenantId,
            isSensitive);
    }

    private bool IsSensitivePath(PathString path)
    {
        foreach (var sensitive in _sensitivePaths)
        {
            if (path.StartsWithSegments(sensitive, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }
}
