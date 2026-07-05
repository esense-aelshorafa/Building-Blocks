using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using eSense.PlatformX.BuildingBlocks.Observability.Logging;

namespace eSense.PlatformX.BuildingBlocks.Observability.Extensions;

/// <summary>
/// <see cref="IServiceCollection"/> extensions for platform observability.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers platform observability services:
    /// <list type="bullet">
    ///   <item><see cref="LoggingOptions"/> configured via <paramref name="configure"/>.</item>
    ///   <item><see cref="Microsoft.AspNetCore.Http.IHttpContextAccessor"/> (required by <see cref="CorrelationIdEnricher"/>).</item>
    ///   <item><see cref="CorrelationIdEnricher"/> as a singleton.</item>
    ///   <item>OpenTelemetry tracing with ASP.NET Core + HttpClient instrumentation and W3C propagation.</item>
    /// </list>
    /// Call this before <c>UsePlatformSerilog()</c> so the DI container is ready.
    /// </summary>
    public static IServiceCollection AddPlatformObservability(
        this IServiceCollection services,
        Action<LoggingOptions> configure)
    {
        var options = new LoggingOptions();
        configure(options);

        services.AddSingleton(options);
        services.AddHttpContextAccessor();
        services.AddSingleton<CorrelationIdEnricher>();

        // OpenTelemetry tracing — W3C TraceContext + Baggage propagation by default.
        services.AddOpenTelemetry()
            .ConfigureResource(resource =>
                resource.AddService(options.ApplicationName))
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation(opts =>
                    {
                        // Record exceptions so span status reflects errors.
                        opts.RecordException = true;
                    })
                    .AddHttpClientInstrumentation(opts =>
                    {
                        // Propagate W3C traceparent / tracestate to all downstream calls.
                        opts.RecordException = true;
                    });

                // Console exporter for development; swap for OTLP in production.
                tracing.AddConsoleExporter();
            });

        return services;
    }
}
