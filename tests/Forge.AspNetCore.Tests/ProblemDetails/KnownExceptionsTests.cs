using FluentAssertions;
using Forge.AspNetCore.ProblemDetails.KnownExceptions;
using Forge.Responses;
using Xunit;

namespace Forge.AspNetCore.Tests.ProblemDetails;

public sealed class KnownExceptionsTests
{
    [Fact]
    public void NotFoundException_default_message()
    {
        var ex = new NotFoundException();
        ex.Message.Should().Contain("not found", because: "default message describes the failure");
    }

    [Fact]
    public void NotFoundException_custom_message()
    {
        var ex = new NotFoundException("User 42 not found");
        ex.Message.Should().Be("User 42 not found");
    }

    [Fact]
    public void NotFoundException_with_inner()
    {
        var inner = new InvalidOperationException("inner");
        var ex = new NotFoundException("not found", inner);
        ex.InnerException.Should().BeSameAs(inner);
    }

    [Fact]
    public void ConflictException_default_message()
    {
        new ConflictException().Message.Should().Contain("conflict");
    }

    [Fact]
    public void ConflictException_custom_message_and_inner()
    {
        var inner = new InvalidOperationException();
        var ex = new ConflictException("conflict happened", inner);
        ex.Message.Should().Be("conflict happened");
        ex.InnerException.Should().BeSameAs(inner);
    }

    [Fact]
    public void ValidationException_no_errors_yields_empty_list()
    {
        new ValidationException().Errors.Should().BeEmpty();
        new ValidationException("msg").Errors.Should().BeEmpty();
        new ValidationException("msg", new Exception()).Errors.Should().BeEmpty();
    }

    [Fact]
    public void ValidationException_carries_supplied_errors()
    {
        var errors = new List<ApiError>
        {
            new("REQUIRED", "Email required", "email"),
            new("FORMAT", "Bad format", "phone"),
        };

        var ex = new ValidationException(errors);

        ex.Errors.Should().HaveCount(2);
        ex.Errors[0].Field.Should().Be("email");
    }

    [Fact]
    public void ValidationException_custom_message_with_errors()
    {
        var ex = new ValidationException("msg", new List<ApiError> { new("E", "m") });
        ex.Message.Should().Be("msg");
        ex.Errors.Should().HaveCount(1);
    }

    [Fact]
    public void ValidationException_rejects_null_errors()
    {
        FluentActions.Invoking(() => new ValidationException((IReadOnlyList<ApiError>)null!)).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => new ValidationException("msg", (IReadOnlyList<ApiError>)null!)).Should().Throw<ArgumentNullException>();
    }
}
