using eSense.PlatformX.BuildingBlocks.Common.Enums;

namespace eSense.PlatformX.BuildingBlocks.Infrastructure.Persistence;

/// <summary>
/// Configuration options for database connectivity.
/// </summary>
public sealed class DatabaseOptions
{
    public DatabaseProvider Provider { get; set; } = DatabaseProvider.SqlServer;
    public string ConnectionString { get; set; } = string.Empty;
    public bool EnableSensitiveDataLogging { get; set; } = false;
}
