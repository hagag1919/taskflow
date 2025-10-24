namespace TaskFlow.Application.Comments.Dtos;

public class CommentDto
{
    public Guid Id { get; init; }

    public Guid TaskId { get; init; }

    public Guid AuthorId { get; init; }

    public string AuthorName { get; init; } = string.Empty;

    public string Body { get; init; } = string.Empty;

    public DateTime CreatedAt { get; init; }
}
