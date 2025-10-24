namespace TaskFlow.Application.Common.Pagination;

public sealed class PagedResult<T>
{
    public IReadOnlyCollection<T> Items { get; }

    public int TotalCount { get; }

    public int Page { get; }

    public int PageSize { get; }

    public PagedResult(IEnumerable<T> items, int totalCount, int page, int pageSize)
    {
        Items = items.ToArray();
        TotalCount = totalCount;
        Page = page;
        PageSize = pageSize;
    }
}
