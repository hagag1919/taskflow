using TaskFlow.Application.Common.Pagination;
using TaskFlow.Application.Projects.Dtos;

namespace TaskFlow.Application.Abstractions.Services;

public interface IProjectService
{
    Task<ProjectDto> CreateAsync(Guid ownerId, CreateProjectRequest request, CancellationToken cancellationToken = default);

    Task<ProjectDto> UpdateAsync(Guid projectId, UpdateProjectRequest request, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid projectId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<ProjectDto> GetByIdAsync(Guid projectId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<PagedResult<ProjectDto>> SearchAsync(string? searchTerm, Guid? ownerId, PaginationQuery pagination, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default);
}
