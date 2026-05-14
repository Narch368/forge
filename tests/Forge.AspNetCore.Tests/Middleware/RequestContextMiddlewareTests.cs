using System.Net;
using FluentAssertions;
using Forge.AspNetCore.Middleware;
using Forge.AspNetCore.RequestContext;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace Forge.AspNetCore.Tests.Middleware;

public sealed class RequestContextMiddlewareTests
{
    [Fact]
    public async Task Populates_all_fields_from_HttpContext()
    {
        var middleware = new RequestContextMiddleware(_ => Task.CompletedTask);
        var ctx = new DefaultHttpContext();
        ctx.Items[CorrelationIdMiddleware.CorrelationIdItemKey] = "cid-1";
        ctx.Connection.RemoteIpAddress = IPAddress.Parse("10.0.0.42");
        ctx.Request.Headers.UserAgent = "agent-x";
        ctx.Request.Path = "/items/1";
        ctx.Request.Method = "GET";

        var rc = new ForgeRequestContext();

        var before = DateTimeOffset.UtcNow.AddSeconds(-1);
        await middleware.InvokeAsync(ctx, rc);
        var after = DateTimeOffset.UtcNow.AddSeconds(1);

        rc.CorrelationId.Should().Be("cid-1");
        rc.IpAddress.Should().Be("10.0.0.42");
        rc.UserAgent.Should().Be("agent-x");
        rc.RequestPath.Should().Be("/items/1");
        rc.HttpMethod.Should().Be("GET");
        rc.RequestStartedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }

    [Fact]
    public async Task Correlation_id_defaults_to_empty_when_missing()
    {
        var middleware = new RequestContextMiddleware(_ => Task.CompletedTask);
        var ctx = new DefaultHttpContext();
        var rc = new ForgeRequestContext();

        await middleware.InvokeAsync(ctx, rc);

        rc.CorrelationId.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_rejects_null_next()
    {
        FluentActions.Invoking(() => new RequestContextMiddleware(null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public async Task InvokeAsync_rejects_null_arguments()
    {
        var middleware = new RequestContextMiddleware(_ => Task.CompletedTask);

        await FluentActions.Invoking(() => middleware.InvokeAsync(null!, new ForgeRequestContext())).Should().ThrowAsync<ArgumentNullException>();
        await FluentActions.Invoking(() => middleware.InvokeAsync(new DefaultHttpContext(), null!)).Should().ThrowAsync<ArgumentNullException>();
    }
}
