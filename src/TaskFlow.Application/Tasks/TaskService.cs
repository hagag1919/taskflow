using TaskFlow.Application.Abstractions.Persistence;
using TaskFlow.Application.Abstractions.Services;
using TaskFlow.Application.Common.Exceptions;
using TaskFlow.Application.Common.Mapping;
using TaskFlow.Application.Common.Pagination;
using TaskFlow.Application.Tasks.Dtos;
using TaskFlow.Domain.Entities;
using DomainTaskStatus = TaskFlow.Domain.Enums.TaskStatus;

namespace TaskFlow.Application.Tasks;

public class TaskService : ITaskService
{
    private readonly IProjectTaskRepository _taskRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TaskService(
        IProjectTaskRepository taskRepository,
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<TaskDto> CreateAsync(Guid projectId, Guid requesterId, bool isAdmin, CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken)
                      ?? throw new NotFoundException($"Project '{projectId}' was not found.");

        EnsureProjectAccess(project, requesterId, isAdmin);

    var status = ParseStatus(request.Status);
        User? assignee = null;

        if (request.AssigneeId.HasValue)
        {
            assignee = await _userRepository.GetByIdAsync(request.AssigneeId.Value, cancellationToken)
                       ?? throw new NotFoundException($"Assignee '{request.AssigneeId}' was not found.");
        }

        var task = new ProjectTask
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Status = status,
            DueDate = request.DueDate?.ToUniversalTime(),
            AssigneeId = request.AssigneeId,
            Assignee = assignee,
            CreatedAt = DateTime.UtcNow
        };

        await _taskRepository.AddAsync(task, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return task.ToDto();
    }

    public async Task<TaskDto> UpdateAsync(Guid taskId, Guid requesterId, bool isAdmin, UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _taskRepository.GetByIdWithDetailsAsync(taskId, cancellationToken)
                       ?? throw new NotFoundException($"Task '{taskId}' was not found.");

        var project = existing.Project ?? await _projectRepository.GetByIdAsync(existing.ProjectId, cancellationToken)
                     ?? throw new NotFoundException($"Project '{existing.ProjectId}' was not found.");

        EnsureProjectAccess(project, requesterId, isAdmin);

        if (request.AssigneeId.HasValue)
        {
            var assignee = await _userRepository.GetByIdAsync(request.AssigneeId.Value, cancellationToken)
                           ?? throw new NotFoundException($"Assignee '{request.AssigneeId}' was not found.");
            existing.AssigneeId = assignee.Id;
            existing.Assignee = assignee;
        }
        else
        {
            existing.AssigneeId = null;
            existing.Assignee = null;
        }

        existing.Title = request.Title.Trim();
        existing.Description = request.Description?.Trim();
        existing.Status = ParseStatus(request.Status);
        existing.DueDate = request.DueDate?.ToUniversalTime();
        existing.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return existing.ToDto();
    }

    public async Task DeleteAsync(Guid taskId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdAsync(taskId, cancellationToken)
                   ?? throw new NotFoundException($"Task '{taskId}' was not found.");

        var project = await _projectRepository.GetByIdAsync(task.ProjectId, cancellationToken)
                      ?? throw new NotFoundException($"Project '{task.ProjectId}' was not found.");

        EnsureProjectAccess(project, requesterId, isAdmin);

        _taskRepository.Remove(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<TaskDto> GetByIdAsync(Guid taskId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdWithDetailsAsync(taskId, cancellationToken)
                   ?? throw new NotFoundException($"Task '{taskId}' was not found.");

        var project = task.Project ?? await _projectRepository.GetByIdAsync(task.ProjectId, cancellationToken)
                     ?? throw new NotFoundException($"Project '{task.ProjectId}' was not found.");

        EnsureProjectAccess(project, requesterId, isAdmin);

        return task.ToDto();
    }

    public async Task<PagedResult<TaskSummaryDto>> SearchAsync(Guid projectId, TaskFilterQuery filter, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken)
                      ?? throw new NotFoundException($"Project '{projectId}' was not found.");

        EnsureProjectAccess(project, requesterId, isAdmin);

        DomainTaskStatus? status = string.IsNullOrWhiteSpace(filter.Status)
            ? null
            : ParseStatus(filter.Status);

        var (items, totalCount) = await _taskRepository.SearchAsync(
            projectId,
            status,
            filter.DueBefore?.ToUniversalTime(),
            filter.DueAfter?.ToUniversalTime(),
            filter.SearchTerm,
            filter,
            cancellationToken);

        var mapped = items.Select(t => t.ToSummaryDto()).ToArray();

        return new PagedResult<TaskSummaryDto>(mapped, totalCount, filter.Page, filter.PageSize);
    }

    private static void EnsureProjectAccess(Project project, Guid requesterId, bool isAdmin)
    {
        if (isAdmin || project.OwnerId == requesterId)
        {
            return;
        }

        throw new ForbiddenException("You do not have permission to modify tasks in this project.");
    }

    private static DomainTaskStatus ParseStatus(string status)
    {
        if (Enum.TryParse<DomainTaskStatus>(status, true, out var parsed))
        {
            return parsed;
        }

        throw new ValidationException($"Status '{status}' is not valid.");
    }
}
