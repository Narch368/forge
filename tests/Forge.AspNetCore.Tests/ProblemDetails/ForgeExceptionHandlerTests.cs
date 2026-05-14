using System.Text.Json;
using FluentAssertions;
using Forge.AspNetCore.Builder;
using Forge.AspNetCore.Middleware;
using Forge.AspNetCore.ProblemDetails;
using Forge.AspNetCore.ProblemDetails.KnownExceptions;
using Forge.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Forge.AspNetCore.Tests.ProblemDetails;

public sealed class ForgeExceptionHandlerTests
{
    private static ForgeExceptionHandler CreateHandler(ForgeOptions? options = null, IHostEnvironment? environment = null)
    {
        return new ForgeExceptionHandler(
            new ExceptionMappingRegistry(),
            options ?? new ForgeOptions { ProblemDetails = new Forge.AspNetCore.Builder.ProblemDetailsOptions() },
            environment ?? new FakeEnvironment("Production"),
            NullLogger<ForgeExceptionHandler>.Instance);
    }

    private static async Task<(int Status, ApiResponse<object>? Body)> HandleAsync(ForgeExceptionHandler handler, Exception exception, HttpContext? ctx = null)
    {
        ctx ??= new DefaultHttpContext { Response = { Body = new MemoryStream() } };
        if (ctx.Response.Body is not MemoryStream)
        {
            ctx.Response.Body = new MemoryStream();
        }

        bool handled = await handler.TryHandleAsync(ctx, exception, default);
        handled.Should().BeTrue();

        ctx.Response.Body.Position = 0;
        var body = await JsonSerializer.DeserializeAsync<ApiResponse<object>>(ctx.Response.Body, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        return (ctx.Response.StatusCode, body);
    }

    [Fact]
    public async Task NotFoundException_writes_404_envelope()
    {
        var (status, body) = await HandleAsync(CreateHandler(), new NotFoundException("user 42 not found"));

        status.Should().Be(404);
        body!.Success.Should().BeFalse();
        body.Errors.Should().HaveCount(1);
        body.Errors[0].Code.Should().Be("NOT_FOUND");
    }

    [Fact]
    public async Task ValidationException_surfaces_carried_errors()
    {
        var apiErrors = new List<ApiError> { new("REQUIRED", "Email required", "email") };
        var (status, body) = await HandleAsync(CreateHandler(), new ValidationException(apiErrors));

        status.Should().Be(422);
        body!.Errors.Should().HaveCount(1);
        body.Errors[0].Field.Should().Be("email");
    }

    [Fact]
    public async Task Unknown_exception_falls_back_to_500_UNHANDLED()
    {
        var (status, body) = await HandleAsync(CreateHandler(), new InvalidOperationException("boom"));

        status.Should().Be(500);
        body!.Errors[0].Code.Should().Be("UNHANDLED");
    }

    [Fact]
    public async Task Development_environment_includes_exception_detail_when_opted_in()
    {
        var handler = CreateHandler(
            options: new ForgeOptions { ProblemDetails = new Forge.AspNetCore.Builder.ProblemDetailsOptions { IncludeDetailInDevelopment = true } },
            environment: new FakeEnvironment(Environments.Development));

        var (_, body) = await HandleAsync(handler, new InvalidOperationException("specific error"));

        body!.Errors[0].Message.Should().Contain("specific error");
    }

    [Fact]
    public async Task Production_environment_emits_generic_message()
    {
        var handler = CreateHandler(environment: new FakeEnvironment("Production"));

        var (_, body) = await HandleAsync(handler, new InvalidOperationException("secret stack"));

        body!.Errors[0].Message.Should().NotContain("secret stack");
    }

    [Fact]
    public async Task Response_meta_carries_correlation_id_from_HttpContext()
    {
        var ctx = new DefaultHttpContext { Response = { Body = new MemoryStream() } };
        ctx.Items[CorrelationIdMiddleware.CorrelationIdItemKey] = "cid-xyz";

        var (_, body) = await HandleAsync(CreateHandler(), new NotFoundException(), ctx);

        body!.Meta.CorrelationId.Should().Be("cid-xyz");
    }

    [Fact]
    public void Constructor_rejects_null_arguments()
    {
        FluentActions.Invoking(() => new ForgeExceptionHandler(null!, new ForgeOptions(), new FakeEnvironment("x"), NullLogger<ForgeExceptionHandler>.Instance))
            .Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => new ForgeExceptionHandler(new ExceptionMappingRegistry(), null!, new FakeEnvironment("x"), NullLogger<ForgeExceptionHandler>.Instance))
            .Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => new ForgeExceptionHandler(new ExceptionMappingRegistry(), new ForgeOptions(), null!, NullLogger<ForgeExceptionHandler>.Instance))
            .Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => new ForgeExceptionHandler(new ExceptionMappingRegistry(), new ForgeOptions(), new FakeEnvironment("x"), null!))
            .Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public async Task TryHandleAsync_rejects_null_arguments()
    {
        var handler = CreateHandler();

        await FluentActions.Invoking(() => handler.TryHandleAsync(null!, new Exception(), default).AsTask()).Should().ThrowAsync<ArgumentNullException>();
        await FluentActions.Invoking(() => handler.TryHandleAsync(new DefaultHttpContext(), null!, default).AsTask()).Should().ThrowAsync<ArgumentNullException>();
    }

    private sealed class FakeEnvironment : IHostEnvironment
    {
        public FakeEnvironment(string name)
        {
            EnvironmentName = name;
        }

        public string EnvironmentName { get; set; }

        public string ApplicationName { get; set; } = "TestApp";

        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;

        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } = new Microsoft.Extensions.FileProviders.NullFileProvider();
    }
}
