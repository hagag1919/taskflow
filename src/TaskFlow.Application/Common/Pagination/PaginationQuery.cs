namespace TaskFlow.Application.Common.Pagination;

public record class PaginationQuery
{
    public int Page { get; }

    public int PageSize { get; }

    public PaginationQuery(int page = 1, int pageSize = 20)
    {
        Page = Math.Clamp(page, 1, int.MaxValue);
        PageSize = Math.Clamp(pageSize, 1, 200);
    }
}
