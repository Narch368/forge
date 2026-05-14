using FluentAssertions;
using Forge.Pagination;
using Xunit;

namespace Forge.Tests.Pagination;

public sealed class PagedResultTests
{
    [Fact]
    public void Defaults_have_empty_items_and_zero_totals()
    {
        var result = new PagedResult<int>();

        result.Items.Should().BeEmpty();
        result.Page.Should().Be(0);
        result.Size.Should().Be(0);
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
        result.HasNext.Should().BeFalse();
        result.HasPrev.Should().BeFalse();
    }

    [Theory]
    [InlineData(0L, 10, 0)]
    [InlineData(1L, 10, 1)]
    [InlineData(10L, 10, 1)]
    [InlineData(11L, 10, 2)]
    [InlineData(100L, 10, 10)]
    [InlineData(101L, 10, 11)]
    public void TotalPages_rounds_up(long totalCount, int size, int expectedPages)
    {
        var result = new PagedResult<int> { Size = size, TotalCount = totalCount };

        result.TotalPages.Should().Be(expectedPages);
    }

    [Fact]
    public void TotalPages_is_zero_when_size_is_zero()
    {
        new PagedResult<int> { Size = 0, TotalCount = 100 }.TotalPages.Should().Be(0);
    }

    [Theory]
    [InlineData(1, 10, 100L, true, false)] // first page
    [InlineData(5, 10, 100L, true, true)] // middle
    [InlineData(10, 10, 100L, false, true)] // last page
    [InlineData(1, 10, 5L, false, false)] // only one partial page
    public void HasNext_and_HasPrev_at_boundaries(int page, int size, long total, bool hasNext, bool hasPrev)
    {
        var result = new PagedResult<int>
        {
            Page = page,
            Size = size,
            TotalCount = total,
        };

        result.HasNext.Should().Be(hasNext);
        result.HasPrev.Should().Be(hasPrev);
    }

    [Fact]
    public void Empty_returns_zero_count_with_echoed_page_and_size()
    {
        var req = new PageRequest { Page = 3, Size = 50 };

        var result = PagedResult<int>.Empty(req);

        result.Items.Should().BeEmpty();
        result.Page.Should().Be(3);
        result.Size.Should().Be(50);
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
        result.HasNext.Should().BeFalse();
        result.HasPrev.Should().BeTrue();
    }

    [Fact]
    public void Empty_rejects_null_request()
    {
        FluentActions.Invoking(() => PagedResult<int>.Empty(null!)).Should().Throw<ArgumentNullException>();
    }
}
