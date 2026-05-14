using FluentAssertions;
using Forge.Results;
using Xunit;

namespace Forge.Tests.Results;

public sealed class ResultExtensionsTests
{
    private static readonly Error SampleError = Error.NotFound("X", "msg");

    [Fact]
    public void Map_projects_success_value()
    {
        Result<int> input = 21;

        var mapped = input.Map(v => v * 2);

        mapped.IsSuccess.Should().BeTrue();
        mapped.Value.Should().Be(42);
    }

    [Fact]
    public void Map_propagates_failure_unchanged()
    {
        Result<int> input = Result<int>.Failure(SampleError);

        var mapped = input.Map(v => v.ToString(System.Globalization.CultureInfo.InvariantCulture));

        mapped.IsFailure.Should().BeTrue();
        mapped.Error.Should().Be(SampleError);
    }

    [Fact]
    public void Map_rejects_null_mapper()
    {
        Result<int> input = 1;
        FluentActions.Invoking(() => input.Map<int, int>(null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Bind_chains_on_success()
    {
        Result<int> input = 10;

        var bound = input.Bind(v => Result<string>.Success($"v={v}"));

        bound.IsSuccess.Should().BeTrue();
        bound.Value.Should().Be("v=10");
    }

    [Fact]
    public void Bind_short_circuits_on_failure()
    {
        var input = Result<int>.Failure(SampleError);
        var called = false;

        var bound = input.Bind<int, int>(_ =>
        {
            called = true;
            return Result<int>.Success(0);
        });

        called.Should().BeFalse();
        bound.IsFailure.Should().BeTrue();
        bound.Error.Should().Be(SampleError);
    }

    [Fact]
    public void Bind_rejects_null_binder()
    {
        Result<int> input = 1;
        FluentActions.Invoking(() => input.Bind<int, int>(null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Tap_runs_action_on_success()
    {
        var captured = 0;
        Result<int> input = 7;

        var returned = input.Tap(v => captured = v);

        captured.Should().Be(7);
        returned.Should().Be(input);
    }

    [Fact]
    public void Tap_skips_action_on_failure()
    {
        var called = false;
        var input = Result<int>.Failure(SampleError);

        input.Tap(_ => called = true);

        called.Should().BeFalse();
    }

    [Fact]
    public void Tap_rejects_null_action()
    {
        Result<int> input = 1;
        FluentActions.Invoking(() => input.Tap(null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Match_picks_success_branch()
    {
        Result<int> input = 5;

        var output = input.Match(v => $"ok:{v}", e => $"err:{e.Code}");

        output.Should().Be("ok:5");
    }

    [Fact]
    public void Match_picks_failure_branch()
    {
        var input = Result<int>.Failure(SampleError);

        var output = input.Match(v => $"ok:{v}", e => $"err:{e.Code}");

        output.Should().Be("err:X");
    }

    [Fact]
    public void Match_rejects_null_callbacks()
    {
        Result<int> input = 1;
        FluentActions.Invoking(() => input.Match<int, int>(null!, _ => 0)).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => input.Match<int, int>(v => v, null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void NonGeneric_Match_picks_success_branch()
    {
        var output = Result.Success().Match(() => "ok", _ => "err");
        output.Should().Be("ok");
    }

    [Fact]
    public void NonGeneric_Match_picks_failure_branch()
    {
        var output = Result.Failure(SampleError).Match(() => "ok", e => $"err:{e.Code}");
        output.Should().Be("err:X");
    }

    [Fact]
    public void MapError_transforms_error_on_failure()
    {
        var input = Result<int>.Failure(SampleError);

        var mapped = input.MapError(e => Error.Conflict("WRAPPED", e.Message));

        mapped.IsFailure.Should().BeTrue();
        mapped.Error.Code.Should().Be("WRAPPED");
        mapped.Error.Type.Should().Be(ErrorType.Conflict);
    }

    [Fact]
    public void MapError_leaves_success_untouched()
    {
        Result<int> input = 1;
        var mapper = (Error _) => Error.Failure("WRAP", "x");

        var output = input.MapError(mapper);

        output.Should().Be(input);
    }

    [Fact]
    public async Task MapAsync_projects_success_value()
    {
        Result<int> input = 21;

        var mapped = await input.MapAsync(async v =>
        {
            await Task.Yield();
            return v * 2;
        });

        mapped.IsSuccess.Should().BeTrue();
        mapped.Value.Should().Be(42);
    }

    [Fact]
    public async Task MapAsync_propagates_failure()
    {
        var input = Result<int>.Failure(SampleError);

        var mapped = await input.MapAsync(v => Task.FromResult(v * 2));

        mapped.IsFailure.Should().BeTrue();
        mapped.Error.Should().Be(SampleError);
    }

    [Fact]
    public async Task BindAsync_chains_on_success()
    {
        Result<int> input = 10;

        var bound = await input.BindAsync(v => Task.FromResult(Result<string>.Success($"v={v}")));

        bound.IsSuccess.Should().BeTrue();
        bound.Value.Should().Be("v=10");
    }

    [Fact]
    public async Task BindAsync_short_circuits_on_failure()
    {
        var input = Result<int>.Failure(SampleError);

        var bound = await input.BindAsync(_ => Task.FromResult(Result<int>.Success(0)));

        bound.IsFailure.Should().BeTrue();
        bound.Error.Should().Be(SampleError);
    }

    [Fact]
    public async Task Map_over_TaskOfResult_propagates_to_inner()
    {
        Task<Result<int>> input = Task.FromResult<Result<int>>(21);

        var mapped = await input.Map(v => v * 2);

        mapped.IsSuccess.Should().BeTrue();
        mapped.Value.Should().Be(42);
    }

    [Fact]
    public async Task Bind_over_TaskOfResult_propagates_to_inner()
    {
        Task<Result<int>> input = Task.FromResult<Result<int>>(5);

        var bound = await input.Bind(v => Result<string>.Success($"v={v}"));

        bound.Value.Should().Be("v=5");
    }
}
