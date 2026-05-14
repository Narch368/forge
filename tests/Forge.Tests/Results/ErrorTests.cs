using FluentAssertions;
using Forge.Results;
using Xunit;

namespace Forge.Tests.Results;

public sealed class ErrorTests
{
    [Fact]
    public void None_sentinel_has_empty_strings_and_None_type()
    {
        Error.None.Code.Should().BeEmpty();
        Error.None.Message.Should().BeEmpty();
        Error.None.Type.Should().Be(ErrorType.None);
    }

    [Fact]
    public void NotFound_factory_produces_NotFound_type()
    {
        var error = Error.NotFound("USER_NOT_FOUND", "User 42 does not exist.");

        error.Code.Should().Be("USER_NOT_FOUND");
        error.Message.Should().Be("User 42 does not exist.");
        error.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public void Validation_factory_produces_Validation_type()
    {
        Error.Validation("EMAIL_REQUIRED", "Email is required.").Type.Should().Be(ErrorType.Validation);
    }

    [Fact]
    public void Conflict_factory_produces_Conflict_type()
    {
        Error.Conflict("DUPLICATE", "Already exists.").Type.Should().Be(ErrorType.Conflict);
    }

    [Fact]
    public void Forbidden_factory_produces_Forbidden_type()
    {
        Error.Forbidden("FORBIDDEN", "Not allowed.").Type.Should().Be(ErrorType.Forbidden);
    }

    [Fact]
    public void Unauthorized_factory_produces_Unauthorized_type()
    {
        Error.Unauthorized("UNAUTHORIZED", "Sign in.").Type.Should().Be(ErrorType.Unauthorized);
    }

    [Fact]
    public void Failure_factory_produces_Failure_type()
    {
        Error.Failure("OOPS", "Boom.").Type.Should().Be(ErrorType.Failure);
    }

    [Theory]
    [InlineData(null, "msg")]
    [InlineData("CODE", null)]
    public void Factories_reject_null_inputs(string? code, string? message)
    {
        FluentActions.Invoking(() => Error.NotFound(code!, message!)).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => Error.Validation(code!, message!)).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => Error.Conflict(code!, message!)).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => Error.Forbidden(code!, message!)).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => Error.Unauthorized(code!, message!)).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => Error.Failure(code!, message!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Records_have_value_equality()
    {
        var a = Error.NotFound("X", "msg");
        var b = Error.NotFound("X", "msg");
        var c = Error.NotFound("X", "different");

        a.Should().Be(b);
        a.Should().NotBe(c);
        a.GetHashCode().Should().Be(b.GetHashCode());
    }
}
