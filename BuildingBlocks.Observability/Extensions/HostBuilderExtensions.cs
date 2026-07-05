using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;
using eSense.PlatformX.BuildingBlocks.Observability.Logging;

namespace eSense.PlatformX.BuildingBlocks.Observability.Extensions;

/// <summary>
/// Extension methods for configuring Serilog on both
/// <see cref="IHostBuilder"/> (Worker / generic host) and
/// <see cref="WebApplicationBuilder"/> (ASP.NET Core API) projects.
/// </summary>
public static class HostBuilderExtensions
{
    /// <summary>
    /// Configures Serilog as the logging provider for a generic <see cref="IHostBuilder"/>.
    /// Reads <see cref="LoggingOptions"/> from the DI container (register via
    /// <c>AddPlatformObservability</c> first, or fall back to defaults).
    /// </summary>
    public static IHostBuilder UsePlatformSerilog(this IHostBuilder hostBuilder)
    {
        return hostBuilder.UseSerilog((context, services, loggerConfig) =>
            ConfigureSerilog(loggerConfig, services));
    }

    /// <summary>
    /// Configures Serilog as the logging provider for a <see cref="WebApplicationBuilder"/>.
    /// Reads <see cref="LoggingOptions"/> from the DI container (register via
    /// <c>AddPlatformObservability</c> first, or fall back to defaults).
    /// </summary>
    public static WebApplicationBuilder UsePlatformSerilog(this WebApplicationBuilder builder)
    {
        builder.Host.UsePlatformSerilog();
        return builder;
    }

    // ------------------------------------------------------------------
    // Shared Serilog configuration
    // ------------------------------------------------------------------

    internal static void ConfigureSerilog(LoggerConfiguration loggerConfig, IServiceProvider services)
    {
        var options = services.GetService<LoggingOptions>() ?? new LoggingOptions();

        var level = Enum.TryParse<LogEventLevel>(options.MinimumLevel, ignoreCase: true, out var parsed)
            ? parsed
            : LogEventLevel.Information;

        loggerConfig
            .MinimumLevel.Is(level)
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithEnvironmentName()
            .Enrich.WithThreadId()
            .Enrich.WithProperty("Application", options.ApplicationName);

        // Correlation ID enricher — only available when IHttpContextAccessor is registered.
        if (options.EnableCorrelationId)
        {
            var enricher = services.GetService<CorrelationIdEnricher>();
            if (enricher is not null)
                loggerConfig.Enrich.With(enricher);
        }

        if (options.WriteToConsole)
        {
            loggerConfig.WriteTo.Console(
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{Application}] [{CorrelationId}] {Message:lj}{NewLine}{Exception}");
        }

        if (options.WriteToFile && !string.IsNullOrWhiteSpace(options.FilePath))
        {
            loggerConfig.WriteTo.File(
                path: options.FilePath,
                rollingInterval: RollingInterval.Day,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{Application}] [{CorrelationId}] {Message:lj}{NewLine}{Exception}",
                retainedFileCountLimit: 30);
        }

        if (options.WriteToFileJson && !string.IsNullOrWhiteSpace(options.FileJsonPath))
        {
            loggerConfig.WriteTo.File(
                formatter: new CompactJsonFormatter(),
                path: options.FileJsonPath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30);
        }
    }
}
