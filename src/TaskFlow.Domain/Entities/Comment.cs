namespace TaskFlow.Domain.Entities;

public class Comment : AuditableEntity
{
    public Guid TaskId { get; set; }

    public ProjectTask? Task { get; set; }

    public Guid AuthorId { get; set; }

    public User? Author { get; set; }

    public string Body { get; set; } = string.Empty;
}
