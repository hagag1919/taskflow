using TaskFlow.Application.Common.Pagination;
using TaskFlow.Domain.Entities;
using DomainTaskStatus = TaskFlow.Domain.Enums.TaskStatus;

namespace TaskFlow.Application.Abstractions.Persistence;

public interface IProjectTaskRepository
{
    Task<ProjectTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ProjectTask?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(ProjectTask task, CancellationToken cancellationToken = default);

    void Remove(ProjectTask task);

    Task<(IReadOnlyList<ProjectTask> Items, int TotalCount)> SearchAsync(
        Guid projectId,
    DomainTaskStatus? status,
        DateTime? dueBefore,
        DateTime? dueAfter,
        string? searchTerm,
        PaginationQuery pagination,
        CancellationToken cancellationToken = default);
}
