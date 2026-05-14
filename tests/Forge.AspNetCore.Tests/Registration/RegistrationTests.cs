using FluentAssertions;
using Forge.AspNetCore.Builder;
using Forge.AspNetCore.ProblemDetails;
using Forge.AspNetCore.Registration;
using Forge.AspNetCore.RequestContext;
using Forge.RequestContext;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Forge.AspNetCore.Tests.Registration;

public sealed class RegistrationTests
{
    [Fact]
    public void AddForge_with_no_arguments_enables_all_default_features()
    {
        var services = new ServiceCollection();

        services.AddForge();
        var sp = services.BuildServiceProvider();
        var options = sp.GetRequiredService<ForgeOptions>();

        options.ResponseEnvelope.Should().NotBeNull();
        options.ExceptionHandler.Should().NotBeNull();
        options.CorrelationId.Should().NotBeNull();
        options.RequestLogging.Should().NotBeNull();
        options.ProblemDetails.Should().NotBeNull();
    }

    [Fact]
    public void AddForge_with_configure_skips_features_not_opted_into()
    {
        var services = new ServiceCollection();

        services.AddForge(builder => builder.UseCorrelationId());
        var sp = services.BuildServiceProvider();
        var options = sp.GetRequiredService<ForgeOptions>();

        options.CorrelationId.Should().NotBeNull();
        options.ResponseEnvelope.Should().BeNull();
        options.ExceptionHandler.Should().BeNull();
        options.RequestLogging.Should().BeNull();
        options.ProblemDetails.Should().BeNull();
    }

    [Fact]
    public void AddForge_registers_RequestContext_as_scoped()
    {
        var services = new ServiceCollection();
        services.AddForge();

        var sp = services.BuildServiceProvider();
        using var scope = sp.CreateScope();

        var rc = scope.ServiceProvider.GetRequiredService<IRequestContext>();
        var rcAgain = scope.ServiceProvider.GetRequiredService<IRequestContext>();
        var concrete = scope.ServiceProvider.GetRequiredService<ForgeRequestContext>();

        rc.Should().BeSameAs(rcAgain);
        rc.Should().BeSameAs(concrete);
    }

    [Fact]
    public void AddForge_with_exception_handler_registers_handler_and_problem_details()
    {
        var services = new ServiceCollection();
        services.AddForge(b => b.UseGlobalExceptionHandler());

        services.Should().Contain(d => d.ServiceType == typeof(IExceptionHandler));
    }

    [Fact]
    public void AddForge_rejects_null_services()
    {
        IServiceCollection services = null!;
        FluentActions.Invoking(() => services.AddForge()).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public async Task UseForge_wires_middleware_pipeline_when_invoked_via_TestServer()
    {
        using IHost host = await new HostBuilder()
            .ConfigureWebHost(web =>
            {
                web.UseTestServer();
                web.ConfigureServices(services =>
                {
                    services.AddForge();
                    services.AddRouting();
                });
                web.Configure(app =>
                {
                    app.UseForge();
                    app.UseRouting();
                    app.UseEndpoints(endpoints =>
                    {
                        endpoints.MapGet("/", () => "ok");
                    });
                });
            })
            .StartAsync();

        var client = host.GetTestClient();
        var response = await client.GetAsync(new Uri("/", UriKind.Relative));

        response.IsSuccessStatusCode.Should().BeTrue();
        response.Headers.Should().Contain(h => h.Key == "X-Correlation-Id");
    }

    [Fact]
    public void UseForge_rejects_null_app()
    {
        IApplicationBuilder app = null!;
        FluentActions.Invoking(() => app.UseForge()).Should().Throw<ArgumentNullException>();
    }
}
