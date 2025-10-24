using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Abstractions.Persistence;
using TaskFlow.Application.Common.Pagination;
using TaskFlow.Domain.Entities;
using DomainTaskStatus = TaskFlow.Domain.Enums.TaskStatus;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Repositories;

public class ProjectTaskRepository : IProjectTaskRepository
{
    private readonly TaskFlowDbContext _dbContext;

    public ProjectTaskRepository(TaskFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ProjectTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Tasks
            .Include(t => t.Assignee)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public Task<ProjectTask?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Tasks
            .Include(t => t.Project)
                .ThenInclude(p => p.Owner)
            .Include(t => t.Assignee)
            .Include(t => t.Comments)
                .ThenInclude(c => c.Author)
            .Include(t => t.Attachments)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task AddAsync(ProjectTask task, CancellationToken cancellationToken = default)
    {
        await _dbContext.Tasks.AddAsync(task, cancellationToken);
    }

    public void Remove(ProjectTask task)
    {
        _dbContext.Tasks.Remove(task);
    }

    public async Task<(IReadOnlyList<ProjectTask> Items, int TotalCount)> SearchAsync(
        Guid projectId,
        DomainTaskStatus? status,
        DateTime? dueBefore,
        DateTime? dueAfter,
        string? searchTerm,
        PaginationQuery pagination,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Comments)
                .ThenInclude(c => c.Author)
            .Where(t => t.ProjectId == projectId)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        if (dueBefore.HasValue)
        {
            query = query.Where(t => t.DueDate <= dueBefore.Value);
        }

        if (dueAfter.HasValue)
        {
            query = query.Where(t => t.DueDate >= dueAfter.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(t => EF.Functions.Like(t.Title, $"%{term}%") || EF.Functions.Like(t.Description ?? string.Empty, $"%{term}%"));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
