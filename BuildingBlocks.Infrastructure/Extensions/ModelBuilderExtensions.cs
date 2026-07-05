using System.Linq.Expressions;
using eSense.PlatformX.BuildingBlocks.Common.Entities;
using Microsoft.EntityFrameworkCore;

namespace eSense.PlatformX.BuildingBlocks.Infrastructure.Extensions;

public static class ModelBuilderExtensions
{
    public static ModelBuilder ApplyTenantFilter<T>(this ModelBuilder modelBuilder, Guid tenantId)
        where T : BaseEntity
    {
        var parameter = Expression.Parameter(typeof(T), "e");
        var tenantProperty = Expression.Property(parameter, "TenantId");
        var tenantValue = Expression.Constant(tenantId);
        var filter = Expression.Equal(tenantProperty, tenantValue);
        var lambda = Expression.Lambda<Func<T, bool>>(filter, parameter);

        modelBuilder.Entity<T>().HasQueryFilter(lambda);

        return modelBuilder;
    }

    public static ModelBuilder ApplySoftDeleteFilter<T>(this ModelBuilder modelBuilder)
        where T : BaseEntity
    {
        var parameter = Expression.Parameter(typeof(T), "e");
        var isDeletedProperty = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
        var filter = Expression.Equal(isDeletedProperty, Expression.Constant(false));
        var lambda = Expression.Lambda<Func<T, bool>>(filter, parameter);

        modelBuilder.Entity<T>().HasQueryFilter(lambda);

        return modelBuilder;
    }
}
