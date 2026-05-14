using FluentAssertions;
using Forge.AspNetCore.Builder;
using Forge.AspNetCore.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Forge.AspNetCore.Tests.Middleware;

public sealed class RequestLoggingMiddlewareTests
{
    [Fact]
    public async Task Emits_start_and_finish_log_entries()
    {
        var logger = new CapturingLogger();
        var middleware = new RequestLoggingMiddleware(_ => Task.CompletedTask, new RequestLoggingOptions(), logger);
        var ctx = new DefaultHttpContext();
        ctx.Request.Method = "GET";
        ctx.Request.Path = "/items";
        ctx.Response.StatusCode = 200;

        await middleware.InvokeAsync(ctx);

        logger.Entries.Should().HaveCount(2);
        logger.Entries[0].State.Should().Contain("started");
        logger.Entries[1].State.Should().Contain("finished");
    }

    [Fact]
    public async Task Skips_logging_when_logger_disabled_below_minimum_level()
    {
        var logger = new CapturingLogger { Enabled = false };
        var middleware = new RequestLoggingMiddleware(_ => Task.CompletedTask, new RequestLoggingOptions(), logger);
        var ctx = new DefaultHttpContext();

        await middleware.InvokeAsync(ctx);

        logger.Entries.Should().BeEmpty();
    }

    [Fact]
    public async Task Finish_log_is_emitted_even_when_downstream_throws()
    {
        var logger = new CapturingLogger();
        var middleware = new RequestLoggingMiddleware(_ => throw new InvalidOperationException("boom"), new RequestLoggingOptions(), logger);
        var ctx = new DefaultHttpContext();

        Func<Task> act = async () => await middleware.InvokeAsync(ctx);

        await act.Should().ThrowAsync<InvalidOperationException>();
        logger.Entries.Should().HaveCount(2);
    }

    [Fact]
    public void Constructor_rejects_null_arguments()
    {
        FluentActions.Invoking(() => new RequestLoggingMiddleware(null!, new RequestLoggingOptions(), NullLogger<RequestLoggingMiddleware>.Instance)).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => new RequestLoggingMiddleware(_ => Task.CompletedTask, null!, NullLogger<RequestLoggingMiddleware>.Instance)).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => new RequestLoggingMiddleware(_ => Task.CompletedTask, new RequestLoggingOptions(), null!)).Should().Throw<ArgumentNullException>();
    }

    private sealed class CapturingLogger : ILogger<RequestLoggingMiddleware>
    {
        public bool Enabled { get; set; } = true;

        public List<LogEntry> Entries { get; } = [];

        public IDisposable BeginScope<TState>(TState state)
            where TState : notnull => NullScope.Instance;

        public bool IsEnabled(LogLevel logLevel) => Enabled;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            Entries.Add(new LogEntry(logLevel, formatter(state, exception)));
        }
    }

    private sealed record LogEntry(LogLevel Level, string State);

    private sealed class NullScope : IDisposable
    {
        public static readonly NullScope Instance = new();

        public void Dispose()
        {
        }
    }
}
