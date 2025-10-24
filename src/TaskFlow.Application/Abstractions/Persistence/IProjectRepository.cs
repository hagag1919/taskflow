using TaskFlow.Application.Common.Pagination;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Abstractions.Persistence;

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Project?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(Project project, CancellationToken cancellationToken = default);

    void Remove(Project project);

    Task<(IReadOnlyList<Project> Items, int TotalCount)> SearchAsync(
        string? searchTerm,
        Guid? ownerId,
        PaginationQuery pagination,
        CancellationToken cancellationToken = default);
}
