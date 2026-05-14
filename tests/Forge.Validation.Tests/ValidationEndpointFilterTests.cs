using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using FluentValidation;
using Forge.AspNetCore.Registration;
using Forge.Responses;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Forge.Validation.Tests;

public sealed class ValidationEndpointFilterTests
{
    public sealed record CreateUserRequest(string Name, int Age);

    public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
    {
        public CreateUserRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithErrorCode("NAME_REQUIRED");
            RuleFor(x => x.Age).GreaterThan(0).WithErrorCode("AGE_POSITIVE");
        }
    }

    private static async Task<IHost> BuildHostAsync(Action<IEndpointRouteBuilder> mapRoutes)
    {
        return await new HostBuilder()
            .ConfigureWebHost(web =>
            {
                web.UseTestServer();
                web.ConfigureServices(services =>
                {
                    services.AddForge();
                    services.AddForgeValidation(v => v.AddValidatorsFromAssemblyContaining<ValidationEndpointFilterTests>());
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
    public async Task Valid_request_passes_through_to_endpoint()
    {
        using var host = await BuildHostAsync(endpoints =>
        {
            endpoints.MapPost("/users", (CreateUserRequest req) => Microsoft.AspNetCore.Http.Results.Ok(req))
                .WithForgeValidation();
        });

        var client = host.GetTestClient();
        var response = await client.PostAsJsonAsync(new Uri("/users", UriKind.Relative), new CreateUserRequest("Ada", 30));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Invalid_request_returns_422_with_field_errors()
    {
        using var host = await BuildHostAsync(endpoints =>
        {
            endpoints.MapPost("/users", (CreateUserRequest req) => Microsoft.AspNetCore.Http.Results.Ok(req))
                .WithForgeValidation();
        });

        var client = host.GetTestClient();
        var response = await client.PostAsJsonAsync(new Uri("/users", UriKind.Relative), new CreateUserRequest(string.Empty, 0));

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        body!.Success.Should().BeFalse();
        body.Errors.Should().HaveCount(2);
        body.Errors.Should().Contain(e => e.Code == "NAME_REQUIRED" && e.Field == "Name");
        body.Errors.Should().Contain(e => e.Code == "AGE_POSITIVE" && e.Field == "Age");
    }

    public sealed record UnvalidatedRequest(string Label);

    [Fact]
    public async Task Type_without_validator_passes_through()
    {
        using var host = await BuildHostAsync(endpoints =>
        {
            endpoints.MapPost("/items", (UnvalidatedRequest req) => Microsoft.AspNetCore.Http.Results.Ok(req))
                .WithForgeValidation();
        });

        var client = host.GetTestClient();
        var response = await client.PostAsJsonAsync(new Uri("/items", UriKind.Relative), new UnvalidatedRequest("hello"));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public void WithForgeValidation_rejects_null_builder()
    {
        RouteHandlerBuilder builder = null!;
        FluentActions.Invoking(() => builder.WithForgeValidation()).Should().Throw<ArgumentNullException>();
    }
}
