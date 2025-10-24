using TaskFlow.Application.Common.Pagination;
using TaskFlow.Application.Tasks.Dtos;

namespace TaskFlow.Application.Abstractions.Services;

public interface ITaskService
{
    Task<TaskDto> CreateAsync(Guid projectId, Guid requesterId, bool isAdmin, CreateTaskRequest request, CancellationToken cancellationToken = default);

    Task<TaskDto> UpdateAsync(Guid taskId, Guid requesterId, bool isAdmin, UpdateTaskRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid taskId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<TaskDto> GetByIdAsync(Guid taskId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<PagedResult<TaskSummaryDto>> SearchAsync(Guid projectId, TaskFilterQuery filter, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default);
}
