using System.Text.Json;
using FluentAssertions;
using Forge.Responses;
using Xunit;

namespace Forge.Tests.Responses;

public sealed class ApiResponseTests
{
    private static readonly ApiMeta FixedMeta = new()
    {
        CorrelationId = "01J9TEST",
        Timestamp = new DateTimeOffset(2026, 5, 14, 10, 30, 0, TimeSpan.Zero),
        Version = "v1",
    };

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false,
    };

    [Fact]
    public void Ok_sets_Success_true_and_carries_data()
    {
        var response = ApiResponse<string>.Ok("payload", FixedMeta);

        response.Success.Should().BeTrue();
        response.Data.Should().Be("payload");
        response.Errors.Should().BeEmpty();
        response.Meta.Should().Be(FixedMeta);
    }

    [Fact]
    public void Ok_default_meta_is_populated_when_omitted()
    {
        var response = ApiResponse<string>.Ok("payload");

        response.Meta.Should().NotBeNull();
        response.Meta.Timestamp.Should().BeOnOrBefore(DateTimeOffset.UtcNow.AddSeconds(1));
    }

    [Fact]
    public void Fail_single_error_sets_Success_false()
    {
        var response = ApiResponse<string>.Fail(new ApiError("NOT_FOUND", "User 42 not found"), FixedMeta);

        response.Success.Should().BeFalse();
        response.Data.Should().BeNull();
        response.Errors.Should().HaveCount(1);
        response.Errors[0].Code.Should().Be("NOT_FOUND");
    }

    [Fact]
    public void Fail_list_carries_all_errors()
    {
        var errors = new List<ApiError>
        {
            new("E1", "m1"),
            new("E2", "m2", "f2"),
        };

        var response = ApiResponse<int>.Fail(errors, FixedMeta);

        response.Errors.Should().HaveCount(2);
        response.Errors[1].Field.Should().Be("f2");
    }

    [Fact]
    public void Fail_rejects_null_errors()
    {
        FluentActions.Invoking(() => ApiResponse<int>.Fail((IReadOnlyList<ApiError>)null!)).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => ApiResponse<int>.Fail((ApiError)null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Success_envelope_serializes_to_expected_shape()
    {
        var response = ApiResponse<Sample>.Ok(new Sample(42, "Sample"), FixedMeta);

        var json = JsonSerializer.Serialize(response, JsonOpts);

        json.Should().Be(
            "{\"success\":true," +
            "\"data\":{\"id\":42,\"name\":\"Sample\"}," +
            "\"errors\":[]," +
            "\"meta\":{\"correlationId\":\"01J9TEST\",\"timestamp\":\"2026-05-14T10:30:00+00:00\",\"version\":\"v1\"}}");
    }

    [Fact]
    public void Failure_envelope_serializes_to_expected_shape()
    {
        var response = ApiResponse<Sample>.Fail(
            new ApiError("NOT_FOUND", "User 42 not found"),
            FixedMeta);

        var json = JsonSerializer.Serialize(response, JsonOpts);

        json.Should().Be(
            "{\"success\":false," +
            "\"data\":null," +
            "\"errors\":[{\"code\":\"NOT_FOUND\",\"message\":\"User 42 not found\",\"field\":null}]," +
            "\"meta\":{\"correlationId\":\"01J9TEST\",\"timestamp\":\"2026-05-14T10:30:00+00:00\",\"version\":\"v1\"}}");
    }

    private sealed record Sample(int Id, string Name);
}
