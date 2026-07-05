using System.Linq.Expressions;
using System.Reflection;
using eSense.PlatformX.BuildingBlocks.Common.Entities;
using eSense.PlatformX.BuildingBlocks.Common.Events;
using eSense.PlatformX.BuildingBlocks.MultiTenancy.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace eSense.PlatformX.BuildingBlocks.Infrastructure.Persistence;

/// <summary>
/// Base DbContext that provides tenant isolation, soft-delete filtering,
/// audit column population, and domain event dispatching.
/// </summary>
public abstract class BaseDbContext : DbContext
{
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly IDomainEventDispatcher? _domainEventDispatcher;

    // EF Core parameterized query filter reads this field per-instance (survives model caching).
    private Guid _currentTenantId;

    protected BaseDbContext(
        DbContextOptions options,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        IDomainEventDispatcher? domainEventDispatcher = null)
        : base(options)
    {
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
        _domainEventDispatcher = domainEventDispatcher;
        _currentTenantId = _currentUser.TenantId != Guid.Empty
            ? _currentUser.TenantId
            : _tenantContext.TenantId;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var tenantIdFieldInfo = typeof(BaseDbContext)
            .GetField("_currentTenantId", BindingFlags.Instance | BindingFlags.NonPublic)!;

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                continue;

            // Soft-delete filter
            var parameter = Expression.Parameter(entityType.ClrType, "e");
            var isDeletedProperty = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
            var isDeletedFilter = Expression.Equal(isDeletedProperty, Expression.Constant(false));

            // Only apply tenant filter if entity has TenantId property
            Expression combinedFilter;
            var tenantProp = entityType.ClrType.GetProperty("TenantId", BindingFlags.Public | BindingFlags.Instance);
            if (tenantProp is not null && tenantProp.PropertyType == typeof(Guid))
            {
                // Tenant isolation filter: e.TenantId == this._currentTenantId
                // Using a field on the DbContext so EF Core parameterizes it per-instance.
                var tenantIdProperty = Expression.Property(parameter, "TenantId");
                var dbContextConstant = Expression.Constant(this);
                var currentTenantId = Expression.Field(dbContextConstant, tenantIdFieldInfo);
                var tenantFilter = Expression.Equal(tenantIdProperty, currentTenantId);

                combinedFilter = Expression.AndAlso(isDeletedFilter, tenantFilter);
            }
            else
            {
                combinedFilter = isDeletedFilter;
            }

            var lambda = Expression.Lambda(combinedFilter, parameter);
            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
        }
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInfo();
        SetTenantOnNewEntities();
        HandleSoftDelete();

        var domainEvents = CollectDomainEvents();

        var result = await base.SaveChangesAsync(cancellationToken);

        if (domainEvents.Count > 0 && _domainEventDispatcher is not null)
        {
            await _domainEventDispatcher.DispatchAsync(domainEvents, cancellationToken);
        }

        return result;
    }

    private void ApplyAuditInfo()
    {
        var now = DateTimeOffset.UtcNow;
        var userId = _currentUser.IsAuthenticated ? _currentUser.UserId : (Guid?)null;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.CreatedBy = userId;
                    break;

                case EntityState.Modified:
                    entry.Entity.ModifiedAt = now;
                    entry.Entity.ModifiedBy = userId;
                    break;
            }
        }
    }

    private void SetTenantOnNewEntities()
    {
        var tenantId = _tenantContext.TenantId;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>()
                     .Where(e => e.State == EntityState.Added))
        {
            var tenantProp = entry.Entity.GetType().GetProperty("TenantId", BindingFlags.Public | BindingFlags.Instance);
            if (tenantProp is not null && tenantProp.CanWrite && tenantProp.PropertyType == typeof(Guid))
            {
                var currentValue = (Guid)tenantProp.GetValue(entry.Entity)!;
                if (currentValue == Guid.Empty)
                {
                    tenantProp.SetValue(entry.Entity, tenantId);
                }
            }
        }
    }

    private void HandleSoftDelete()
    {
        var now = DateTimeOffset.UtcNow;
        var userId = _currentUser.IsAuthenticated ? _currentUser.UserId : (Guid?)null;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>()
                     .Where(e => e.State == EntityState.Deleted))
        {
            entry.State = EntityState.Modified;
            entry.Entity.IsDeleted = true;
            entry.Entity.DeletedAt = now;
            entry.Entity.DeletedBy = userId;
        }
    }

    private List<IDomainEvent> CollectDomainEvents()
    {
        var entities = ChangeTracker.Entries<BaseEntity>()
            .Where(e => e.Entity.DomainEvents is { Count: > 0 })
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = entities
            .SelectMany(e => e.DomainEvents)
            .ToList();

        foreach (var entity in entities)
        {
            entity.ClearDomainEvents();
        }

        return domainEvents;
    }
}
