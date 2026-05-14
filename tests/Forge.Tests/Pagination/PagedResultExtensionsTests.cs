using FluentAssertions;
using Forge.Pagination;
using Xunit;

namespace Forge.Tests.Pagination;

public sealed class PagedResultExtensionsTests
{
    [Fact]
    public void ToPagedResult_returns_first_page()
    {
        var source = Enumerable.Range(1, 50);
        var req = new PageRequest { Page = 1, Size = 10 };

        var paged = source.ToPagedResult(req);

        paged.Items.Should().Equal(1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
        paged.Page.Should().Be(1);
        paged.Size.Should().Be(10);
        paged.TotalCount.Should().Be(50);
        paged.TotalPages.Should().Be(5);
        paged.HasNext.Should().BeTrue();
        paged.HasPrev.Should().BeFalse();
    }

    [Fact]
    public void ToPagedResult_returns_middle_page()
    {
        var paged = Enumerable.Range(1, 50).ToPagedResult(new PageRequest { Page = 3, Size = 10 });

        paged.Items.Should().Equal(21, 22, 23, 24, 25, 26, 27, 28, 29, 30);
        paged.HasNext.Should().BeTrue();
        paged.HasPrev.Should().BeTrue();
    }

    [Fact]
    public void ToPagedResult_returns_last_partial_page()
    {
        var paged = Enumerable.Range(1, 25).ToPagedResult(new PageRequest { Page = 3, Size = 10 });

        paged.Items.Should().Equal(21, 22, 23, 24, 25);
        paged.HasNext.Should().BeFalse();
        paged.HasPrev.Should().BeTrue();
    }

    [Fact]
    public void ToPagedResult_returns_empty_page_when_beyond_total()
    {
        var paged = Enumerable.Range(1, 5).ToPagedResult(new PageRequest { Page = 10, Size = 10 });

        paged.Items.Should().BeEmpty();
        paged.TotalCount.Should().Be(5);
    }

    [Fact]
    public void ToPagedResult_clamps_oversize_request()
    {
        var paged = Enumerable.Range(1, 5).ToPagedResult(new PageRequest { Page = 1, Size = 1000 });

        paged.Size.Should().Be(PageRequest.MaxSize);
        paged.Items.Should().HaveCount(5);
    }

    [Fact]
    public void ToPagedResult_rejects_null_source()
    {
        IEnumerable<int>? source = null;

        FluentActions.Invoking(() => source!.ToPagedResult(new PageRequest())).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void ToPagedResult_rejects_null_request()
    {
        FluentActions.Invoking(() => Enumerable.Empty<int>().ToPagedResult(null!)).Should().Throw<ArgumentNullException>();
    }
}
