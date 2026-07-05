using System.Linq.Expressions;
using eSense.PlatformX.BuildingBlocks.Common.Entities;
using eSense.PlatformX.BuildingBlocks.Infrastructure.Persistence;
using eSense.PlatformX.BuildingBlocks.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;

namespace eSense.PlatformX.BuildingBlocks.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly BaseDbContext DbContext;
    protected readonly DbSet<T> DbSet;

    public Repository(BaseDbContext dbContext)
    {
        DbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        DbSet = dbContext.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await DbSet.FirstOrDefaultAsync(e => e.Id == id, ct);
    }

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct)
    {
        return await DbSet.ToListAsync(ct);
    }

    public async Task<IReadOnlyList<T>> GetAsync(Expression<Func<T, bool>> predicate, CancellationToken ct)
    {
        return await DbSet.Where(predicate).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<T>> GetAsync(ISpecification<T> spec, CancellationToken ct)
    {
        var query = SpecificationEvaluator<T>.GetQuery(DbSet.AsQueryable(), spec);
        return await query.ToListAsync(ct);
    }

    public async Task AddAsync(T entity, CancellationToken ct)
    {
        await DbSet.AddAsync(entity, ct);
    }

    public void Update(T entity)
    {
        DbSet.Update(entity);
    }

    public void Delete(T entity)
    {
        if (entity is null)
            throw new ArgumentNullException(nameof(entity));

        entity.IsDeleted = true;
        DbSet.Update(entity);
    }

    public void HardDelete(T entity)
    {
        if (entity is null)
            throw new ArgumentNullException(nameof(entity));

        DbSet.Remove(entity);
    }

    public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate, CancellationToken ct)
    {
        return predicate is null
            ? await DbSet.CountAsync(ct)
            : await DbSet.CountAsync(predicate, ct);
    }

    public async Task<int> CountAsync(ISpecification<T> spec, CancellationToken ct)
    {
        var query = spec.Criteria is not null
            ? DbSet.Where(spec.Criteria)
            : DbSet.AsQueryable();

        return await query.CountAsync(ct);
    }


}
