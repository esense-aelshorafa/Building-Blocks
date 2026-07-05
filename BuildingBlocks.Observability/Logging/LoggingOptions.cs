namespace eSense.PlatformX.BuildingBlocks.Observability.Logging;

/// <summary>
/// Configuration options for the platform Serilog setup.
/// Bind from <c>appsettings.json</c> or configure inline via
/// <c>AddPlatformObservability(opts => { ... })</c>.
/// </summary>
public sealed class LoggingOptions
{
    /// <summary>Human-readable name of the service, written to every log event.</summary>
    public string ApplicationName { get; set; } = "PlatformX";

    /// <summary>
    /// Serilog minimum level string (Verbose, Debug, Information, Warning, Error, Fatal).
    /// Defaults to <c>"Information"</c>.
    /// </summary>
    public string MinimumLevel { get; set; } = "Information";

    /// <summary>Write log events to the console sink. Defaults to <c>true</c>.</summary>
    public bool WriteToConsole { get; set; } = true;

    /// <summary>Write log events to a rolling file sink (plain text). Defaults to <c>false</c>.</summary>
    public bool WriteToFile { get; set; } = false;

    /// <summary>
    /// Path template for the rolling plain-text file sink, e.g. <c>logs/myservice-.log</c>.
    /// Required when <see cref="WriteToFile"/> is <c>true</c>.
    /// </summary>
    public string? FilePath { get; set; }

    /// <summary>
    /// Write log events to a rolling JSON file sink (compact JSON, one object per line).
    /// Defaults to <c>false</c>.
    /// </summary>
    public bool WriteToFileJson { get; set; } = false;

    /// <summary>
    /// Path template for the rolling JSON file sink, e.g. <c>logs/myservice-.json</c>.
    /// Required when <see cref="WriteToFileJson"/> is <c>true</c>.
    /// </summary>
    public string? FileJsonPath { get; set; }

    /// <summary>
    /// Propagate <c>X-Correlation-Id</c> through requests and enrich log events.
    /// Defaults to <c>true</c>.
    /// </summary>
    public bool EnableCorrelationId { get; set; } = true;

    /// <summary>
    /// Enable structured request/response logging middleware.
    /// Logs method, path, status code, duration, correlation ID, and tenant ID.
    /// Defaults to <c>true</c>.
    /// </summary>
    public bool EnableRequestLogging { get; set; } = true;

    /// <summary>
    /// Path prefixes for which request body logging is suppressed (e.g. auth endpoints).
    /// Comparison is case-insensitive prefix match.
    /// </summary>
    public string[] SensitivePaths { get; set; } = ["/api/identity/auth"];
}
