using TaskFlow.Application.Common.Pagination;

namespace TaskFlow.Application.Tasks.Dtos;

public record class TaskFilterQuery : PaginationQuery
{
    public TaskFilterQuery(int page = 1, int pageSize = 20) : base(page, pageSize)
    {
    }

    public string? Status { get; init; }

    public DateTime? DueBefore { get; init; }

    public DateTime? DueAfter { get; init; }

    public string? SearchTerm { get; init; }
}
