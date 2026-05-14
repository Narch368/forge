using FluentAssertions;
using Forge.AspNetCore.Builder;
using Forge.AspNetCore.ProblemDetails;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Forge.AspNetCore.Tests.Builder;

public sealed class ForgeBuilderTests
{
    private static ForgeBuilder CreateBuilder(out ForgeOptions options, out ExceptionMappingRegistry registry)
    {
        var services = new ServiceCollection();
        options = new ForgeOptions();
        registry = new ExceptionMappingRegistry();
        return new ForgeBuilder(services, options, registry);
    }

    [Fact]
    public void Services_is_the_collection_passed_in()
    {
        var services = new ServiceCollection();
        var builder = new ForgeBuilder(services, new ForgeOptions(), new ExceptionMappingRegistry());

        builder.Services.Should().BeSameAs(services);
    }

    [Fact]
    public void UseStandardResponseEnvelope_returns_self_and_applies_configure()
    {
        var builder = CreateBuilder(out var options, out _);

        var returned = builder.UseStandardResponseEnvelope(o => o.Version = "v9");

        returned.Should().BeSameAs(builder);
        options.ResponseEnvelope.Should().NotBeNull();
        options.ResponseEnvelope!.Version.Should().Be("v9");
        options.ResponseEnvelope.Enabled.Should().BeTrue();
    }

    [Fact]
    public void UseGlobalExceptionHandler_returns_self_and_applies_configure()
    {
        var builder = CreateBuilder(out var options, out _);

        builder.UseGlobalExceptionHandler(o => o.IncludeStackTraceInDevelopment = true);

        options.ExceptionHandler.Should().NotBeNull();
        options.ExceptionHandler!.IncludeStackTraceInDevelopment.Should().BeTrue();
    }

    [Fact]
    public void UseCorrelationId_defaults_header_name_when_not_overridden()
    {
        var builder = CreateBuilder(out var options, out _);

        builder.UseCorrelationId();

        options.CorrelationId.Should().NotBeNull();
        options.CorrelationId!.HeaderName.Should().Be(CorrelationIdOptions.DefaultHeaderName);
        options.CorrelationId.EchoInResponse.Should().BeTrue();
    }

    [Fact]
    public void UseRequestLogging_carries_redacted_headers()
    {
        var builder = CreateBuilder(out var options, out _);

        builder.UseRequestLogging(o => o.IncludeRequestBody = true);

        options.RequestLogging.Should().NotBeNull();
        options.RequestLogging!.IncludeRequestBody.Should().BeTrue();
        options.RequestLogging.RedactHeaders.Should().Contain("Authorization");
    }

    [Fact]
    public void UseProblemDetails_defaults_include_detail_in_development()
    {
        var builder = CreateBuilder(out var options, out _);

        builder.UseProblemDetails();

        options.ProblemDetails.Should().NotBeNull();
        options.ProblemDetails!.IncludeDetailInDevelopment.Should().BeTrue();
    }

    [Fact]
    public void ConfigureJson_creates_and_mutates_options()
    {
        var builder = CreateBuilder(out var options, out _);

        builder.ConfigureJson(json => json.WriteIndented = true);

        options.Json.Should().NotBeNull();
        options.Json!.WriteIndented.Should().BeTrue();
    }

    [Fact]
    public void ConfigureJson_rejects_null()
    {
        var builder = CreateBuilder(out _, out _);

        FluentActions.Invoking(() => builder.ConfigureJson(null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void ConfigureExceptionMapping_invokes_callback_against_registry()
    {
        var builder = CreateBuilder(out _, out var registry);

        builder.ConfigureExceptionMapping(r => r.Register<InvalidOperationException>(418, "TEAPOT"));

        var resolved = registry.Resolve(new InvalidOperationException());
        resolved.StatusCode.Should().Be(418);
        resolved.Code.Should().Be("TEAPOT");
    }

    [Fact]
    public void ConfigureExceptionMapping_rejects_null()
    {
        var builder = CreateBuilder(out _, out _);

        FluentActions.Invoking(() => builder.ConfigureExceptionMapping(null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Repeated_Use_calls_reuse_the_same_options_instance()
    {
        var builder = CreateBuilder(out var options, out _);

        builder.UseCorrelationId(o => o.HeaderName = "X-Custom");
        builder.UseCorrelationId(o => o.EchoInResponse = false);

        options.CorrelationId!.HeaderName.Should().Be("X-Custom");
        options.CorrelationId.EchoInResponse.Should().BeFalse();
    }

    [Fact]
    public void Constructor_rejects_null_arguments()
    {
        FluentActions.Invoking(() => new ForgeBuilder(null!, new ForgeOptions(), new ExceptionMappingRegistry())).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => new ForgeBuilder(new ServiceCollection(), null!, new ExceptionMappingRegistry())).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => new ForgeBuilder(new ServiceCollection(), new ForgeOptions(), null!)).Should().Throw<ArgumentNullException>();
    }
}
