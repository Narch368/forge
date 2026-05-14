using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Forge.Pagination;
using Forge.Responses;
using Forge.Sample.Api.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Forge.IntegrationTests;

public sealed class SampleApiEndToEndTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public SampleApiEndToEndTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GET_users_42_returns_success_envelope_with_user_data()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync(new Uri("/users/42", UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        body!.Success.Should().BeTrue();
        body.Data!.Id.Should().Be(42);
        body.Data.Name.Should().Be("Ada Lovelace");
        body.Errors.Should().BeEmpty();
        body.Meta.Version.Should().Be("v1");
        body.Meta.CorrelationId.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task GET_users_99_returns_404_failure_envelope()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync(new Uri("/users/99", UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        body!.Success.Should().BeFalse();
        body.Errors.Should().ContainSingle(e => e.Code == "USER_NOT_FOUND");
    }

    [Fact]
    public async Task POST_users_with_valid_body_returns_success_envelope()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            new Uri("/users", UriKind.Relative),
            new CreateUserRequest("Grace Hopper", "grace@example.com"));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        body!.Success.Should().BeTrue();
        body.Data!.Name.Should().Be("Grace Hopper");
    }

    [Fact]
    public async Task POST_users_with_invalid_body_returns_422_with_field_errors()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            new Uri("/users", UriKind.Relative),
            new CreateUserRequest(string.Empty, "not-an-email"));

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        body!.Success.Should().BeFalse();
        body.Errors.Should().Contain(e => e.Code == "NAME_REQUIRED" && e.Field == "Name");
        body.Errors.Should().Contain(e => e.Code == "EMAIL_INVALID" && e.Field == "Email");
    }

    [Fact]
    public async Task GET_users_paged_returns_paged_envelope()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync(new Uri("/users?page=1&size=2", UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResult<UserDto>>>();
        body!.Success.Should().BeTrue();
        body.Data!.Items.Should().HaveCount(2);
        body.Data.TotalCount.Should().Be(5);
        body.Data.HasNext.Should().BeTrue();
    }

    [Fact]
    public async Task GET_explode_maps_NotFoundException_to_404_envelope()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync(new Uri("/explode/7", UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        body!.Success.Should().BeFalse();
        body.Errors.Should().ContainSingle(e => e.Code == "NOT_FOUND");
    }

    [Theory]
    [InlineData("/health")]
    [InlineData("/health/ready")]
    [InlineData("/health/live")]
    public async Task Health_endpoints_return_200(string path)
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync(new Uri(path, UriKind.Relative));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Correlation_id_is_echoed_when_supplied()
    {
        var client = _factory.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Get, new Uri("/users/42", UriKind.Relative));
        request.Headers.Add("X-Correlation-Id", "test-correlation-id");

        var response = await client.SendAsync(request);

        response.Headers.GetValues("X-Correlation-Id").Should().ContainSingle("test-correlation-id");
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        body!.Meta.CorrelationId.Should().Be("test-correlation-id");
    }

    [Fact]
    public async Task Correlation_id_is_generated_when_absent()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync(new Uri("/users/42", UriKind.Relative));

        response.Headers.Should().Contain(h => h.Key == "X-Correlation-Id");
    }
}
