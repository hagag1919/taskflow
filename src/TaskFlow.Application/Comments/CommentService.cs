using TaskFlow.Application.Abstractions.Persistence;
using TaskFlow.Application.Abstractions.Services;
using TaskFlow.Application.Comments.Dtos;
using TaskFlow.Application.Common.Exceptions;
using TaskFlow.Application.Common.Mapping;
using TaskFlow.Application.Common.Pagination;

namespace TaskFlow.Application.Comments;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly IProjectTaskRepository _taskRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CommentService(
        ICommentRepository commentRepository,
        IProjectTaskRepository taskRepository,
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _commentRepository = commentRepository;
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CommentDto> CreateAsync(Guid taskId, Guid requesterId, CreateCommentRequest request, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdWithDetailsAsync(taskId, cancellationToken)
                   ?? throw new NotFoundException($"Task '{taskId}' was not found.");

        var project = task.Project ?? await _projectRepository.GetByIdAsync(task.ProjectId, cancellationToken)
                     ?? throw new NotFoundException($"Project '{task.ProjectId}' was not found.");

        var author = await _userRepository.GetByIdAsync(requesterId, cancellationToken)
                     ?? throw new NotFoundException($"User '{requesterId}' was not found.");

        EnsureProjectAccess(project, requesterId, author.Role == Domain.Enums.UserRole.Admin);

        var comment = new Domain.Entities.Comment
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            Task = task,
            AuthorId = requesterId,
            Author = author,
            Body = request.Body.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _commentRepository.AddAsync(comment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return comment.ToDto();
    }

    public async Task DeleteAsync(Guid commentId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var comment = await _commentRepository.GetByIdAsync(commentId, cancellationToken)
                       ?? throw new NotFoundException($"Comment '{commentId}' was not found.");

        var task = await _taskRepository.GetByIdAsync(comment.TaskId, cancellationToken)
                   ?? throw new NotFoundException($"Task '{comment.TaskId}' was not found.");

        var project = await _projectRepository.GetByIdAsync(task.ProjectId, cancellationToken)
                     ?? throw new NotFoundException($"Project '{task.ProjectId}' was not found.");

        if (!isAdmin && comment.AuthorId != requesterId && project.OwnerId != requesterId)
        {
            throw new ForbiddenException("You do not have permission to delete this comment.");
        }

        _commentRepository.Remove(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<CommentDto>> GetByTaskAsync(Guid taskId, PaginationQuery pagination, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdAsync(taskId, cancellationToken)
                   ?? throw new NotFoundException($"Task '{taskId}' was not found.");

        var project = await _projectRepository.GetByIdAsync(task.ProjectId, cancellationToken)
                     ?? throw new NotFoundException($"Project '{task.ProjectId}' was not found.");

        EnsureProjectAccess(project, requesterId, isAdmin);

        var (items, totalCount) = await _commentRepository.GetByTaskAsync(taskId, pagination, cancellationToken);

        var mapped = items.Select(c => c.ToDto()).ToArray();

        return new PagedResult<CommentDto>(mapped, totalCount, pagination.Page, pagination.PageSize);
    }

    private static void EnsureProjectAccess(Domain.Entities.Project project, Guid requesterId, bool isAdmin)
    {
        if (isAdmin || project.OwnerId == requesterId)
        {
            return;
        }

        throw new ForbiddenException("You do not have permission to access this resource.");
    }
}
