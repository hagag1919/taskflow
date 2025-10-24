using TaskFlow.Application.Comments.Dtos;
using TaskFlow.Application.Common.Pagination;

namespace TaskFlow.Application.Abstractions.Services;

public interface ICommentService
{
    Task<CommentDto> CreateAsync(Guid taskId, Guid requesterId, CreateCommentRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid commentId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<PagedResult<CommentDto>> GetByTaskAsync(Guid taskId, PaginationQuery pagination, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default);
}
