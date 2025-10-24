using TaskFlow.Application.Tasks.Dtos;

namespace TaskFlow.Application.Abstractions.Services;

public interface IAttachmentService
{
    Task<TaskAttachmentDto> UploadAsync(Guid taskId, string fileName, Stream content, long fileSize, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid attachmentId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TaskAttachmentDto>> GetByTaskAsync(Guid taskId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<(Stream Content, string ContentType, string FileName)> DownloadAsync(Guid attachmentId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default);
}
