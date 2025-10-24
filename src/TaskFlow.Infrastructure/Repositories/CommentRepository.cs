using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Abstractions.Persistence;
using TaskFlow.Application.Common.Pagination;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly TaskFlowDbContext _dbContext;

    public CommentRepository(TaskFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Comment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Comments
            .Include(c => c.Author)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task AddAsync(Comment comment, CancellationToken cancellationToken = default)
    {
        await _dbContext.Comments.AddAsync(comment, cancellationToken);
    }

    public void Remove(Comment comment)
    {
        _dbContext.Comments.Remove(comment);
    }

    public async Task<(IReadOnlyList<Comment> Items, int TotalCount)> GetByTaskAsync(
        Guid taskId,
        PaginationQuery pagination,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Comments
            .Include(c => c.Author)
            .Where(c => c.TaskId == taskId)
            .OrderByDescending(c => c.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
