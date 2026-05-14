using FluentAssertions;
using Forge.Responses;
using Xunit;

namespace Forge.Tests.Responses;

public sealed class ApiErrorTests
{
    [Fact]
    public void Construction_sets_all_members()
    {
        var error = new ApiError("CODE", "msg", "field");

        error.Code.Should().Be("CODE");
        error.Message.Should().Be("msg");
        error.Field.Should().Be("field");
    }

    [Fact]
    public void Field_defaults_to_null()
    {
        var error = new ApiError("CODE", "msg");

        error.Field.Should().BeNull();
    }

    [Fact]
    public void Equality_is_structural()
    {
        new ApiError("X", "m", "f").Should().Be(new ApiError("X", "m", "f"));
        new ApiError("X", "m").Should().NotBe(new ApiError("X", "m", "f"));
    }
}
