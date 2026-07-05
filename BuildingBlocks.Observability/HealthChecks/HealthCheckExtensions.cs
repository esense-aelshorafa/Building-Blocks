using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace eSense.PlatformX.BuildingBlocks.Observability.HealthChecks;

/// <summary>
/// Extension methods for registering and mapping platform health checks.
/// </summary>
public static class HealthCheckExtensions
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    /// <summary>
    /// Registers the basic platform health check services.
    /// Call this from <c>IServiceCollection</c> during application startup.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="serviceName">
    /// A human-readable name for this service, included in the health check response.
    /// Defaults to <c>"PlatformX"</c>.
    /// </param>
    public static IHealthChecksBuilder AddPlatformHealthChecks(
        this IServiceCollection services,
        string serviceName = "PlatformX")
    {
        return services
            .AddHealthChecks()
            .AddCheck(serviceName, () => HealthCheckResult.Healthy("Service is running."));
    }

    /// <summary>
    /// Maps the <c>/health</c> endpoint and returns a JSON body that includes
    /// the service name, overall status, and individual check results.
    /// </summary>
    /// <param name="app">The application builder.</param>
    /// <param name="pattern">The health check endpoint path. Defaults to <c>/health</c>.</param>
    public static IApplicationBuilder MapPlatformHealthChecks(
        this WebApplication app,
        string pattern = "/health")
    {
        app.MapHealthChecks(pattern, new HealthCheckOptions
        {
            ResponseWriter = async (context, report) =>
            {
                context.Response.ContentType = "application/json";

                var response = new HealthCheckResponse(
                    Status: report.Status.ToString(),
                    TotalDuration: report.TotalDuration,
                    Checks: report.Entries.Select(e => new HealthCheckEntry(
                        Name: e.Key,
                        Status: e.Value.Status.ToString(),
                        Description: e.Value.Description,
                        Duration: e.Value.Duration,
                        Data: e.Value.Data.Count > 0
                            ? e.Value.Data.ToDictionary(k => k.Key, k => k.Value)
                            : null
                    )).ToArray()
                );

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(response, JsonOptions));
            }
        });

        return app;
    }
}

/// <summary>JSON response body for the <c>/health</c> endpoint.</summary>
internal sealed record HealthCheckResponse(
    string Status,
    TimeSpan TotalDuration,
    IReadOnlyList<HealthCheckEntry> Checks);

/// <summary>Per-check entry within the health response.</summary>
internal sealed record HealthCheckEntry(
    string Name,
    string Status,
    string? Description,
    TimeSpan Duration,
    IReadOnlyDictionary<string, object>? Data);
