using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using eSense.PlatformX.BuildingBlocks.Observability.Logging;
using eSense.PlatformX.BuildingBlocks.Observability.Middleware;

namespace eSense.PlatformX.BuildingBlocks.Observability.Extensions;

public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// Registers the <see cref="GlobalExceptionHandlerMiddleware"/> in the ASP.NET Core
    /// pipeline. Should be called as early as possible — before routing and endpoints.
    /// </summary>
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
        => app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

    /// <summary>
    /// Registers the <see cref="CorrelationIdMiddleware"/> in the ASP.NET Core pipeline.
    /// Propagates or generates the <c>X-Correlation-Id</c> header for the request scope.
    /// </summary>
    public static IApplicationBuilder UseCorrelationId(this IApplicationBuilder app)
        => app.UseMiddleware<CorrelationIdMiddleware>();

    /// <summary>
    /// Registers the <see cref="RequestLoggingMiddleware"/> in the ASP.NET Core pipeline.
    /// Emits a structured log entry per request with method, path, status, duration,
    /// correlation ID and tenant ID.
    /// </summary>
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app)
        => app.UseMiddleware<RequestLoggingMiddleware>();

    /// <summary>
    /// Adds the full platform observability pipeline to a <see cref="WebApplication"/>:
    /// <list type="bullet">
    ///   <item><see cref="CorrelationIdMiddleware"/> — propagates / generates <c>X-Correlation-Id</c>.</item>
    ///   <item><see cref="RequestLoggingMiddleware"/> — structured per-request log with method, path, status, duration, correlation ID, tenant ID.</item>
    ///   <item><see cref="GlobalExceptionHandlerMiddleware"/> — maps unhandled exceptions to structured JSON.</item>
    /// </list>
    /// Call this as early as possible in the middleware pipeline, before routing and endpoints.
    /// <para>
    /// <see cref="CorrelationIdMiddleware"/> is only added when <see cref="LoggingOptions.EnableCorrelationId"/>
    /// is <c>true</c> (the default). Register options via <c>AddPlatformObservability()</c>.
    /// </para>
    /// </summary>
    public static WebApplication UsePlatformObservability(this WebApplication app)
    {
        var options = app.Services.GetService<LoggingOptions>() ?? new LoggingOptions();

        if (options.EnableCorrelationId)
            app.UseMiddleware<CorrelationIdMiddleware>();

        if (options.EnableRequestLogging)
            app.UseMiddleware<RequestLoggingMiddleware>();

        app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

        return app;
    }
}
