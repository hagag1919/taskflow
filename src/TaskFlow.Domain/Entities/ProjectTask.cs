using DomainTaskStatus = TaskFlow.Domain.Enums.TaskStatus;

namespace TaskFlow.Domain.Entities;

public class ProjectTask : AuditableEntity
{
    public Guid ProjectId { get; set; }

    public Project? Project { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DomainTaskStatus Status { get; set; } = DomainTaskStatus.ToDo;

    public DateTime? DueDate { get; set; }

    public Guid? AssigneeId { get; set; }

    public User? Assignee { get; set; }

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public ICollection<TaskAttachment> Attachments { get; set; } = new List<TaskAttachment>();
}
