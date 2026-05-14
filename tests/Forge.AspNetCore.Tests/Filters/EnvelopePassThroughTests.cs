using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Forge.AspNetCore.EndpointConventions;
using Forge.AspNetCore.Registration;
using Forge.Responses;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Forge.AspNetCore.Tests.Filters;

public sealed class EnvelopePassThroughTests
{
    private static async Task<IHost> BuildHostAsync(Action<IEndpointRouteBuilder> mapRoutes)
    {
        return await new HostBuilder()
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
                    app.UseEndpoints(mapRoutes);
                });
            })
            .StartAsync();
    }

    [Fact]
    public async Task IResult_returns_are_left_unchanged()
    {
        using var host = await BuildHostAsync(endpoints =>
        {
            endpoints.MapGet("/raw", () => Microsoft.AspNetCore.Http.Results.Text("plain"))
                .WithApiResponseEnvelope();
        });

        var client = host.GetTestClient();
        var response = await client.GetAsync(new Uri("/raw", UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).Should().Be("plain");
    }

    [Fact]
    public async Task Null_return_is_wrapped_as_success_with_null_data()
    {
        using var host = await BuildHostAsync(endpoints =>
        {
            endpoints.MapGet("/nullable", () => (string?)null)
                .WithApiResponseEnvelope();
        });

        var client = host.GetTestClient();
        var response = await client.GetAsync(new Uri("/nullable", UriKind.Relative));

        var body = await response.Content.ReadFromJsonAsync<ApiResponse<object?>>();
        body!.Success.Should().BeTrue();
        body.Data.Should().BeNull();
    }
}
