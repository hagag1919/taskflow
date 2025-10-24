using TaskFlow.Application.Common.Pagination;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Abstractions.Persistence;

public interface ICommentRepository
{
    Task<Comment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(Comment comment, CancellationToken cancellationToken = default);

    void Remove(Comment comment);

    Task<(IReadOnlyList<Comment> Items, int TotalCount)> GetByTaskAsync(
        Guid taskId,
        PaginationQuery pagination,
        CancellationToken cancellationToken = default);
}
