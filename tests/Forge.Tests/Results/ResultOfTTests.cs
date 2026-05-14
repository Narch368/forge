using FluentAssertions;
using Forge.Results;
using Xunit;

namespace Forge.Tests.Results;

public sealed class ResultOfTTests
{
    [Fact]
    public void Success_carries_value()
    {
        var result = Result<int>.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Value.Should().Be(42);
        result.Error.Should().Be(Error.None);
    }

    [Fact]
    public void Failure_carries_error_and_default_value()
    {
        var err = Error.NotFound("X", "msg");

        var result = Result<int>.Failure(err);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(err);
        result.Value.Should().Be(0);
    }

    [Fact]
    public void Failure_rejects_null_error()
    {
        FluentActions.Invoking(() => Result<int>.Failure(null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Implicit_conversion_from_value_produces_success()
    {
        Result<string> result = "hello";

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("hello");
    }

    [Fact]
    public void Implicit_conversion_from_error_produces_failure()
    {
        var err = Error.Validation("V", "m");

        Result<string> result = err;

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(err);
        result.Value.Should().BeNull();
    }

    [Fact]
    public void Success_with_reference_value_preserves_identity()
    {
        var payload = new object();

        var result = Result<object>.Success(payload);

        result.Value.Should().BeSameAs(payload);
    }
}
