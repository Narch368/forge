using FluentAssertions;
using Forge.Pagination;
using Xunit;

namespace Forge.Tests.Pagination;

public sealed class PageRequestTests
{
    [Fact]
    public void Defaults_are_page_1_size_20()
    {
        var req = new PageRequest();

        req.Page.Should().Be(1);
        req.Size.Should().Be(PageRequest.DefaultSize);
        req.Size.Should().Be(20);
        req.Sort.Should().BeNull();
    }

    [Theory]
    [InlineData(0, PageRequest.MinSize)]
    [InlineData(-1, PageRequest.MinSize)]
    [InlineData(1, 1)]
    [InlineData(20, 20)]
    [InlineData(PageRequest.MaxSize, PageRequest.MaxSize)]
    [InlineData(PageRequest.MaxSize + 1, PageRequest.MaxSize)]
    [InlineData(int.MaxValue, PageRequest.MaxSize)]
    public void Take_clamps_size_into_range(int requestedSize, int expectedTake)
    {
        var req = new PageRequest { Size = requestedSize };

        req.Take.Should().Be(expectedTake);
    }

    [Theory]
    [InlineData(1, 20, 0)]
    [InlineData(2, 20, 20)]
    [InlineData(3, 50, 100)]
    [InlineData(0, 20, 0)]
    [InlineData(-5, 20, 0)]
    public void Skip_is_computed_from_page_and_take(int page, int size, int expectedSkip)
    {
        var req = new PageRequest { Page = page, Size = size };

        req.Skip.Should().Be(expectedSkip);
    }

    [Fact]
    public void Constants_have_expected_values()
    {
        PageRequest.DefaultSize.Should().Be(20);
        PageRequest.MaxSize.Should().Be(200);
        PageRequest.MinSize.Should().Be(1);
    }
}
