using eSense.PlatformX.BuildingBlocks.Infrastructure.Persistence;

namespace eSense.PlatformX.BuildingBlocks.Infrastructure.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly BaseDbContext _dbContext;

    public UnitOfWork(BaseDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct)
    {
        return await _dbContext.SaveChangesAsync(ct);
    }
}
