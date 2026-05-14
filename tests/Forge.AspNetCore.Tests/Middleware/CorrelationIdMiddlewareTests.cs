using FluentAssertions;
using Forge.AspNetCore.Builder;
using Forge.AspNetCore.Middleware;
using Forge.AspNetCore.Registration;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Forge.AspNetCore.Tests.Middleware;

public sealed class CorrelationIdMiddlewareTests
{
    private static DefaultHttpContext CreateContext()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        return context;
    }

    [Fact]
    public async Task Generates_correlation_id_when_header_absent()
    {
        var middleware = new CorrelationIdMiddleware(_ => Task.CompletedTask, new CorrelationIdOptions());
        var ctx = CreateContext();

        await middleware.InvokeAsync(ctx);

        ctx.Items[CorrelationIdMiddleware.CorrelationIdItemKey].Should().NotBeNull();
        ((string)ctx.Items[CorrelationIdMiddleware.CorrelationIdItemKey]!).Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Uses_incoming_header_when_supplied()
    {
        var middleware = new CorrelationIdMiddleware(_ => Task.CompletedTask, new CorrelationIdOptions());
        var ctx = CreateContext();
        ctx.Request.Headers["X-Correlation-Id"] = "incoming-id";

        await middleware.InvokeAsync(ctx);

        ctx.Items[CorrelationIdMiddleware.CorrelationIdItemKey].Should().Be("incoming-id");
    }

    [Fact]
    public async Task Ignores_whitespace_header_value()
    {
        var middleware = new CorrelationIdMiddleware(_ => Task.CompletedTask, new CorrelationIdOptions());
        var ctx = CreateContext();
        ctx.Request.Headers["X-Correlation-Id"] = "   ";

        await middleware.InvokeAsync(ctx);

        string id = (string)ctx.Items[CorrelationIdMiddleware.CorrelationIdItemKey]!;
        id.Should().NotBeNullOrWhiteSpace();
        id.Should().NotBe("   ");
    }

    private static async Task<IHost> BuildHostAsync(Action<IForgeBuilder>? configure = null)
    {
        return await new HostBuilder()
            .ConfigureWebHost(web =>
            {
                web.UseTestServer();
                web.ConfigureServices(services => services.AddForge(configure));
                web.Configure(app =>
                {
                    app.UseForge();
                    app.Run(async ctx => await ctx.Response.WriteAsync("ok"));
                });
            })
            .StartAsync();
    }

    [Fact]
    public async Task Echoes_correlation_id_in_response_header_by_default()
    {
        using var host = await BuildHostAsync(b => b.UseCorrelationId());

        var client = host.GetTestClient();
        var request = new HttpRequestMessage(HttpMethod.Get, new Uri("/", UriKind.Relative));
        request.Headers.Add("X-Correlation-Id", "echo-me");
        var response = await client.SendAsync(request);

        response.Headers.GetValues("X-Correlation-Id").Should().ContainSingle("echo-me");
    }

    [Fact]
    public async Task Skips_echo_when_disabled()
    {
        using var host = await BuildHostAsync(b => b.UseCorrelationId(o => o.EchoInResponse = false));

        var client = host.GetTestClient();
        var request = new HttpRequestMessage(HttpMethod.Get, new Uri("/", UriKind.Relative));
        request.Headers.Add("X-Correlation-Id", "no-echo");
        var response = await client.SendAsync(request);

        response.Headers.Contains("X-Correlation-Id").Should().BeFalse();
    }

    [Fact]
    public async Task Honours_custom_header_name()
    {
        using var host = await BuildHostAsync(b => b.UseCorrelationId(o => o.HeaderName = "X-Trace"));

        var client = host.GetTestClient();
        var request = new HttpRequestMessage(HttpMethod.Get, new Uri("/", UriKind.Relative));
        request.Headers.Add("X-Trace", "trace-99");
        var response = await client.SendAsync(request);

        response.Headers.GetValues("X-Trace").Should().ContainSingle("trace-99");
    }

    [Fact]
    public void Constructor_rejects_null_arguments()
    {
        FluentActions.Invoking(() => new CorrelationIdMiddleware(null!, new CorrelationIdOptions())).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => new CorrelationIdMiddleware(_ => Task.CompletedTask, null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public async Task InvokeAsync_rejects_null_context()
    {
        var middleware = new CorrelationIdMiddleware(_ => Task.CompletedTask, new CorrelationIdOptions());

        await FluentActions.Invoking(() => middleware.InvokeAsync(null!)).Should().ThrowAsync<ArgumentNullException>();
    }
}
