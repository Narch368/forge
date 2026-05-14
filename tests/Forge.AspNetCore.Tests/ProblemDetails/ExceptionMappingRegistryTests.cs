using FluentAssertions;
using Forge.AspNetCore.ProblemDetails;
using Forge.AspNetCore.ProblemDetails.KnownExceptions;
using Xunit;

namespace Forge.AspNetCore.Tests.ProblemDetails;

public sealed class ExceptionMappingRegistryTests
{
    [Theory]
    [InlineData(typeof(NotFoundException), 404, "NOT_FOUND")]
    [InlineData(typeof(ConflictException), 409, "CONFLICT")]
    [InlineData(typeof(ValidationException), 422, "VALIDATION_FAILED")]
    [InlineData(typeof(UnauthorizedAccessException), 401, "UNAUTHORIZED")]
    [InlineData(typeof(OperationCanceledException), 499, "CLIENT_CLOSED_REQUEST")]
    [InlineData(typeof(TimeoutException), 504, "GATEWAY_TIMEOUT")]
    [InlineData(typeof(NotImplementedException), 501, "NOT_IMPLEMENTED")]
    public void Default_mappings_match_spec(Type exceptionType, int status, string code)
    {
        var registry = new ExceptionMappingRegistry();
        var instance = (Exception)Activator.CreateInstance(exceptionType)!;

        var mapping = registry.Resolve(instance);

        mapping.StatusCode.Should().Be(status);
        mapping.Code.Should().Be(code);
    }

    [Fact]
    public void Unknown_exception_falls_back_to_500_UNHANDLED()
    {
        var registry = new ExceptionMappingRegistry();

        var mapping = registry.Resolve(new InvalidOperationException());

        mapping.StatusCode.Should().Be(500);
        mapping.Code.Should().Be("UNHANDLED");
    }

    [Fact]
    public void Register_overrides_existing_mapping()
    {
        var registry = new ExceptionMappingRegistry();

        registry.Register<NotFoundException>(410, "GONE");

        var mapping = registry.Resolve(new NotFoundException("x"));
        mapping.StatusCode.Should().Be(410);
        mapping.Code.Should().Be("GONE");
    }

    [Fact]
    public void Register_returns_self_for_chaining()
    {
        var registry = new ExceptionMappingRegistry();

        var returned = registry.Register<InvalidCastException>(418, "TEAPOT");

        returned.Should().BeSameAs(registry);
    }

    [Fact]
    public void Resolve_walks_type_hierarchy()
    {
        var registry = new ExceptionMappingRegistry();
        registry.Register<Exception>(503, "BASE");

        var derived = new InvalidOperationException(); // doesn't have its own mapping

        var mapping = registry.Resolve(derived);
        mapping.StatusCode.Should().Be(503);
        mapping.Code.Should().Be("BASE");
    }

    [Fact]
    public void Register_rejects_null_code()
    {
        var registry = new ExceptionMappingRegistry();

        FluentActions.Invoking(() => registry.Register<Exception>(500, null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Resolve_rejects_null_exception()
    {
        var registry = new ExceptionMappingRegistry();

        FluentActions.Invoking(() => registry.Resolve(null!)).Should().Throw<ArgumentNullException>();
    }
}
