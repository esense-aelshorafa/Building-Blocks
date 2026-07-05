using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace eSense.PlatformX.BuildingBlocks.Infrastructure.Extensions;

/// <summary>
/// Opt-in "migrate on startup" helper. Replaces a separate migrator process for
/// container deployments: each service migrates ONLY its own DbContext, so when
/// every service owns a distinct database there is no cross-process contention.
/// </summary>
public static class DatabaseMigrationExtensions
{
    /// <summary>
    /// Applies pending EF Core migrations for <typeparamref name="TContext"/> when
    /// <paramref name="enabled"/> is true. Retries to tolerate a database that is
    /// still accepting connections / warming up at container start.
    /// </summary>
    public static async Task MigrateDatabaseAsync<TContext>(
        this IServiceProvider services,
        bool enabled,
        int maxAttempts = 12,
        CancellationToken cancellationToken = default)
        where TContext : DbContext
    {
        if (!enabled)
            return;

        var logger = services.GetService<ILoggerFactory>()?.CreateLogger("DatabaseMigration");

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                using var scope = services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<TContext>();
                await db.Database.MigrateAsync(cancellationToken);
                logger?.LogInformation("{Context}: database migrations applied.", typeof(TContext).Name);
                return;
            }
            catch (Exception ex) when (attempt < maxAttempts)
            {
                logger?.LogWarning(ex,
                    "{Context}: migration attempt {Attempt}/{Max} failed; retrying in 3s.",
                    typeof(TContext).Name, attempt, maxAttempts);
                await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
            }
        }
    }
}
