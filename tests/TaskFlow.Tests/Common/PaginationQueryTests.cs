using FluentAssertions;
using TaskFlow.Application.Common.Pagination;
using Xunit;

namespace TaskFlow.Tests.Common;

public class PaginationQueryTests
{
    [Theory]
    [InlineData(0, 10, 1, 10)]
    [InlineData(-5, 999, 1, 200)]
    [InlineData(2, 50, 2, 50)]
    public void Constructor_Sanitizes_Input(int page, int pageSize, int expectedPage, int expectedPageSize)
    {
        var query = new PaginationQuery(page, pageSize);

        query.Page.Should().Be(expectedPage);
        query.PageSize.Should().Be(expectedPageSize);
    }
}
