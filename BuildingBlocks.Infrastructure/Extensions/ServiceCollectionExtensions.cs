using eSense.PlatformX.BuildingBlocks.Common.Enums;
using eSense.PlatformX.BuildingBlocks.Infrastructure.Persistence;
using eSense.PlatformX.BuildingBlocks.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace eSense.PlatformX.BuildingBlocks.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPlatformInfrastructure<TContext>(
        this IServiceCollection services,
        Action<DatabaseOptions> configure)
        where TContext : BaseDbContext
    {
        var options = new DatabaseOptions();
        configure(options);

        services.AddDbContext<TContext>((_, dbOptions) =>
        {
            switch (options.Provider)
            {
                case DatabaseProvider.PostgreSQL:
                    dbOptions.UseNpgsql(options.ConnectionString);
                    break;
                default:
                    dbOptions.UseSqlServer(options.ConnectionString);
                    break;
            }

            if (options.EnableSensitiveDataLogging)
            {
                dbOptions.EnableSensitiveDataLogging();
            }

            // Match the design-time factories / migrator: don't throw when the
            // model has drifted from the latest snapshot, so startup migration
            // applies the existing migrations instead of failing.
            dbOptions.ConfigureWarnings(w =>
                w.Ignore(RelationalEventId.PendingModelChangesWarning));
        });

        services.AddScoped<IUnitOfWork>(sp => new UnitOfWork(sp.GetRequiredService<TContext>()));

        return services;
    }
}
