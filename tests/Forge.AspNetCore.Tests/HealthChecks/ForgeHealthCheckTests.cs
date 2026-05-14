using System.Net;
using FluentAssertions;
using Forge.AspNetCore.HealthChecks;
using Forge.AspNetCore.Registration;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Forge.AspNetCore.Tests.HealthChecks;

public sealed class ForgeHealthCheckTests
{
    [Theory]
    [InlineData("/health")]
    [InlineData("/health/ready")]
    [InlineData("/health/live")]
    public async Task Each_endpoint_returns_200_when_no_checks_configured(string path)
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
                    app.UseEndpoints(endpoints => endpoints.MapForgeHealthChecks());
                });
            })
            .StartAsync();

        var client = host.GetTestClient();
        var response = await client.GetAsync(new Uri(path, UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public void MapForgeHealthChecks_rejects_null()
    {
        IEndpointRouteBuilder routes = null!;
        FluentActions.Invoking(() => routes.MapForgeHealthChecks()).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Paths_match_expected_values()
    {
        ForgeHealthCheckExtensions.HealthPath.Should().Be("/health");
        ForgeHealthCheckExtensions.ReadinessPath.Should().Be("/health/ready");
        ForgeHealthCheckExtensions.LivenessPath.Should().Be("/health/live");
    }
}
