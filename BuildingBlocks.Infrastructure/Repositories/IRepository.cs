using System.Linq.Expressions;
using eSense.PlatformX.BuildingBlocks.Common.Entities;
using eSense.PlatformX.BuildingBlocks.Infrastructure.Specifications;

namespace eSense.PlatformX.BuildingBlocks.Infrastructure.Repositories;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct);
    Task<IReadOnlyList<T>> GetAsync(Expression<Func<T, bool>> predicate, CancellationToken ct);
    Task<IReadOnlyList<T>> GetAsync(ISpecification<T> spec, CancellationToken ct);
    Task AddAsync(T entity, CancellationToken ct);
    void Update(T entity);
    void Delete(T entity);
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate, CancellationToken ct);
    Task<int> CountAsync(ISpecification<T> spec, CancellationToken ct);
}
