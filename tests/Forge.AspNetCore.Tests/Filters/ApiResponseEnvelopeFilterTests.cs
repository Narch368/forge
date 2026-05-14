using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Forge.AspNetCore.EndpointConventions;
using Forge.AspNetCore.Registration;
using Forge.Responses;
using Forge.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Forge.AspNetCore.Tests.Filters;

public sealed class ApiResponseEnvelopeFilterTests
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
    public async Task Plain_value_returned_from_endpoint_is_wrapped_in_envelope()
    {
        using IHost host = await BuildHostAsync(endpoints =>
        {
            endpoints.MapGet("/payload", () => new { id = 42, name = "Sample" })
                .WithApiResponseEnvelope();
        });

        var client = host.GetTestClient();
        var response = await client.GetAsync(new Uri("/payload", UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<Sample>>();
        body!.Success.Should().BeTrue();
        body.Data.Should().NotBeNull();
        body.Data!.Id.Should().Be(42);
        body.Errors.Should().BeEmpty();
        body.Meta.CorrelationId.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Successful_Result_is_unwrapped_into_envelope_data()
    {
        using IHost host = await BuildHostAsync(endpoints =>
        {
            endpoints.MapGet("/result", () => Result<Sample>.Success(new Sample(1, "ok")))
                .WithApiResponseEnvelope();
        });

        var client = host.GetTestClient();
        var response = await client.GetAsync(new Uri("/result", UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<Sample>>();
        body!.Success.Should().BeTrue();
        body.Data!.Name.Should().Be("ok");
    }

    [Fact]
    public async Task Failed_Result_with_NotFound_maps_to_404_failure_envelope()
    {
        using IHost host = await BuildHostAsync(endpoints =>
        {
            endpoints.MapGet("/missing", () => Result<Sample>.Failure(Error.NotFound("USER_NOT_FOUND", "User 7 not found")))
                .WithApiResponseEnvelope();
        });

        var client = host.GetTestClient();
        var response = await client.GetAsync(new Uri("/missing", UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<Sample>>();
        body!.Success.Should().BeFalse();
        body.Data.Should().BeNull();
        body.Errors.Should().ContainSingle(e => e.Code == "USER_NOT_FOUND");
    }

    [Fact]
    public async Task Failed_Result_with_Conflict_maps_to_409()
    {
        using IHost host = await BuildHostAsync(endpoints =>
        {
            endpoints.MapGet("/conflict", () => Result<Sample>.Failure(Error.Conflict("DUP", "exists")))
                .WithApiResponseEnvelope();
        });

        var client = host.GetTestClient();
        var response = await client.GetAsync(new Uri("/conflict", UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Filter_short_circuits_when_envelope_disabled()
    {
        using IHost host = await new HostBuilder()
            .ConfigureWebHost(web =>
            {
                web.UseTestServer();
                web.ConfigureServices(services =>
                {
                    services.AddForge(b => b.UseStandardResponseEnvelope(o => o.Enabled = false));
                    services.AddRouting();
                });
                web.Configure(app =>
                {
                    app.UseForge();
                    app.UseRouting();
                    app.UseEndpoints(endpoints =>
                    {
                        endpoints.MapGet("/passthrough", () => new Sample(9, "raw"))
                            .WithApiResponseEnvelope();
                    });
                });
            })
            .StartAsync();

        var client = host.GetTestClient();
        var response = await client.GetAsync(new Uri("/passthrough", UriKind.Relative));

        var raw = await response.Content.ReadAsStringAsync();
        raw.Should().NotContain("\"meta\"", because: "envelope is disabled, the raw value should pass through");
    }

    [Fact]
    public void Constructor_rejects_null_options()
    {
        FluentActions.Invoking(() => new Forge.AspNetCore.Filters.ApiResponseEnvelopeFilter(null!)).Should().Throw<ArgumentNullException>();
    }

    private sealed record Sample(int Id, string Name);
}
