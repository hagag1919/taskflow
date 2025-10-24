namespace TaskFlow.Domain.Entities;

public class TaskAttachment : AuditableEntity
{
    public Guid TaskId { get; set; }

    public ProjectTask? Task { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public long FileSize { get; set; }
}
