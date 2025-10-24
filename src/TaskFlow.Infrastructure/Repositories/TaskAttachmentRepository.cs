using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Abstractions.Persistence;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Repositories;

public class TaskAttachmentRepository : ITaskAttachmentRepository
{
    private readonly TaskFlowDbContext _dbContext;

    public TaskAttachmentRepository(TaskFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TaskAttachment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Attachments.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task AddAsync(TaskAttachment attachment, CancellationToken cancellationToken = default)
    {
        await _dbContext.Attachments.AddAsync(attachment, cancellationToken);
    }

    public void Remove(TaskAttachment attachment)
    {
        _dbContext.Attachments.Remove(attachment);
    }

    public async Task<IReadOnlyList<TaskAttachment>> GetByTaskAsync(Guid taskId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Attachments
            .Where(a => a.TaskId == taskId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
