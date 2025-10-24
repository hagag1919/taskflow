using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Abstractions.Persistence;

public interface ITaskAttachmentRepository
{
    Task<TaskAttachment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(TaskAttachment attachment, CancellationToken cancellationToken = default);

    void Remove(TaskAttachment attachment);

    Task<IReadOnlyList<TaskAttachment>> GetByTaskAsync(Guid taskId, CancellationToken cancellationToken = default);
}
