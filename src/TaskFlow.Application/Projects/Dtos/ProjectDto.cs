using TaskFlow.Application.Tasks.Dtos;

namespace TaskFlow.Application.Projects.Dtos;

public class ProjectDto
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    public Guid OwnerId { get; init; }

    public string OwnerName { get; init; } = string.Empty;

    public DateTime CreatedAt { get; init; }

    public IReadOnlyCollection<TaskSummaryDto> Tasks { get; init; } = Array.Empty<TaskSummaryDto>();
}
