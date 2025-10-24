namespace TaskFlow.Application.Tasks.Dtos;

public class TaskAttachmentDto
{
    public Guid Id { get; init; }

    public string FileName { get; init; } = string.Empty;

    public string FilePath { get; init; } = string.Empty;

    public long FileSize { get; init; }

    public DateTime CreatedAt { get; init; }
}
