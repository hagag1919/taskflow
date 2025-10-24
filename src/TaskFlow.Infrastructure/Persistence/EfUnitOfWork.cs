using TaskFlow.Application.Abstractions.Persistence;

namespace TaskFlow.Infrastructure.Persistence;

public class EfUnitOfWork : IUnitOfWork
{
    private readonly TaskFlowDbContext _dbContext;

    public EfUnitOfWork(TaskFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
