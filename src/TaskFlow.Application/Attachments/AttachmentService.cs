using TaskFlow.Application.Abstractions.Persistence;
using TaskFlow.Application.Abstractions.Services;
using TaskFlow.Application.Common.Exceptions;
using TaskFlow.Application.Common.Mapping;
using TaskFlow.Application.Tasks.Dtos;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Attachments;

public class AttachmentService : IAttachmentService
{
    private readonly ITaskAttachmentRepository _attachmentRepository;
    private readonly IProjectTaskRepository _taskRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly IUnitOfWork _unitOfWork;

    public AttachmentService(
        ITaskAttachmentRepository attachmentRepository,
        IProjectTaskRepository taskRepository,
        IProjectRepository projectRepository,
        IFileStorageService fileStorageService,
        IUnitOfWork unitOfWork)
    {
        _attachmentRepository = attachmentRepository;
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
        _fileStorageService = fileStorageService;
        _unitOfWork = unitOfWork;
    }

    public async Task<TaskAttachmentDto> UploadAsync(Guid taskId, string fileName, Stream content, long fileSize, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdWithDetailsAsync(taskId, cancellationToken)
                   ?? throw new NotFoundException($"Task '{taskId}' was not found.");

        var project = task.Project ?? await _projectRepository.GetByIdAsync(task.ProjectId, cancellationToken)
                     ?? throw new NotFoundException($"Project '{task.ProjectId}' was not found.");

        EnsureProjectAccess(project, requesterId, isAdmin);

        var storedPath = await _fileStorageService.SaveAsync(fileName, content, cancellationToken);

        var attachment = new TaskAttachment
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            FileName = fileName,
            FilePath = storedPath,
            FileSize = fileSize,
            CreatedAt = DateTime.UtcNow
        };

        await _attachmentRepository.AddAsync(attachment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return attachment.ToDto();
    }

    public async Task DeleteAsync(Guid attachmentId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var attachment = await _attachmentRepository.GetByIdAsync(attachmentId, cancellationToken)
                         ?? throw new NotFoundException($"Attachment '{attachmentId}' was not found.");

        var task = await _taskRepository.GetByIdAsync(attachment.TaskId, cancellationToken)
                   ?? throw new NotFoundException($"Task '{attachment.TaskId}' was not found.");

        var project = await _projectRepository.GetByIdAsync(task.ProjectId, cancellationToken)
                     ?? throw new NotFoundException($"Project '{task.ProjectId}' was not found.");

        EnsureProjectAccess(project, requesterId, isAdmin);

        _attachmentRepository.Remove(attachment);
        await _fileStorageService.DeleteAsync(attachment.FilePath, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<TaskAttachmentDto>> GetByTaskAsync(Guid taskId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdAsync(taskId, cancellationToken)
                   ?? throw new NotFoundException($"Task '{taskId}' was not found.");

        var project = await _projectRepository.GetByIdAsync(task.ProjectId, cancellationToken)
                     ?? throw new NotFoundException($"Project '{task.ProjectId}' was not found.");

        EnsureProjectAccess(project, requesterId, isAdmin);

        var attachments = await _attachmentRepository.GetByTaskAsync(taskId, cancellationToken);

        return attachments.Select(a => a.ToDto()).ToArray();
    }

    public async Task<(Stream Content, string ContentType, string FileName)> DownloadAsync(Guid attachmentId, Guid requesterId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var attachment = await _attachmentRepository.GetByIdAsync(attachmentId, cancellationToken)
                         ?? throw new NotFoundException($"Attachment '{attachmentId}' was not found.");

        var task = await _taskRepository.GetByIdAsync(attachment.TaskId, cancellationToken)
                   ?? throw new NotFoundException($"Task '{attachment.TaskId}' was not found.");

        var project = await _projectRepository.GetByIdAsync(task.ProjectId, cancellationToken)
                     ?? throw new NotFoundException($"Project '{task.ProjectId}' was not found.");

        EnsureProjectAccess(project, requesterId, isAdmin);

        var content = await _fileStorageService.GetAsync(attachment.FilePath, cancellationToken);
        var contentType = MimeMapping.GetMimeType(attachment.FileName);

        return (content, contentType, attachment.FileName);
    }

    private static void EnsureProjectAccess(Project project, Guid requesterId, bool isAdmin)
    {
        if (isAdmin || project.OwnerId == requesterId)
        {
            return;
        }

        throw new ForbiddenException("You do not have permission to access attachments for this project.");
    }

    private static class MimeMapping
    {
        private static readonly IReadOnlyDictionary<string, string> Map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".png"] = "image/png",
            [".gif"] = "image/gif",
            [".pdf"] = "application/pdf",
            [".doc"] = "application/msword",
            [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            [".xls"] = "application/vnd.ms-excel",
            [".xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            [".txt"] = "text/plain",
            [".csv"] = "text/csv"
        };

        public static string GetMimeType(string fileName)
        {
            var extension = Path.GetExtension(fileName);
            if (extension is not null && Map.TryGetValue(extension, out var mime))
            {
                return mime;
            }

            return "application/octet-stream";
        }
    }
}
