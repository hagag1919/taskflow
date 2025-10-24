using TaskFlow.Application.Comments.Dtos;

namespace TaskFlow.Application.Tasks.Dtos;

public class TaskSummaryDto
{
    public Guid Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public DateTime? DueDate { get; init; }

    public Guid? AssigneeId { get; init; }

    public string? AssigneeName { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime? UpdatedAt { get; init; }

    public IReadOnlyCollection<CommentDto> Comments { get; init; } = Array.Empty<CommentDto>();
}
