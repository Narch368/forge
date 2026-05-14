using FluentAssertions;
using Forge.Results;
using Xunit;

namespace Forge.Tests.Results;

public sealed class ResultTests
{
    [Fact]
    public void Success_sets_IsSuccess_and_Error_None()
    {
        var result = Result.Success();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Error.Should().Be(Error.None);
    }

    [Fact]
    public void Failure_sets_IsFailure_and_carries_Error()
    {
        var err = Error.NotFound("X", "msg");

        var result = Result.Failure(err);

        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(err);
    }

    [Fact]
    public void Failure_rejects_null_error()
    {
        FluentActions.Invoking(() => Result.Failure(null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Implicit_conversion_from_Error_produces_failed_result()
    {
        var err = Error.Validation("V", "m");

        Result result = err;

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(err);
    }

    [Fact]
    public void Default_struct_is_failure_with_Error_None()
    {
        // record struct default ctor leaves both backing fields at their default values
        Result defaulted = default;

        defaulted.IsSuccess.Should().BeFalse();
        defaulted.Error.Should().BeNull();
    }
}
