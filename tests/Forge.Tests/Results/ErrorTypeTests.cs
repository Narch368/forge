using FluentAssertions;
using Forge.Results;
using Xunit;

namespace Forge.Tests.Results;

public sealed class ErrorTypeTests
{
    [Fact]
    public void Defines_all_expected_categories()
    {
        Enum.GetValues<ErrorType>().Should().BeEquivalentTo(new[]
        {
            ErrorType.None,
            ErrorType.Failure,
            ErrorType.Validation,
            ErrorType.NotFound,
            ErrorType.Conflict,
            ErrorType.Forbidden,
            ErrorType.Unauthorized,
        });
    }

    [Fact]
    public void None_is_default()
    {
        default(ErrorType).Should().Be(ErrorType.None);
    }
}
