using System.Diagnostics;
using Forge.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Forge.AspNetCore.Middleware;

/// <summary>
/// Emits two structured log entries per request — one at the start and one at completion —
/// carrying the correlation id, HTTP method, path, status, and elapsed time.
/// </summary>
/// <remarks>
/// Request and response bodies are not captured unless explicitly opted in via
/// <see cref="RequestLoggingOptions.IncludeRequestBody"/> /
/// <see cref="RequestLoggingOptions.IncludeResponseBody"/>. Header values listed in
/// <see cref="RequestLoggingOptions.RedactHeaders"/> are excluded from the log payload entirely.
/// </remarks>
public sealed class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly RequestLoggingOptions _options;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="RequestLoggingMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next middleware in the pipeline.</param>
    /// <param name="options">The request-logging configuration.</param>
    /// <param name="logger">The logger to write to.</param>
    /// <exception cref="ArgumentNullException">Thrown when any argument is <see langword="null"/>.</exception>
    public RequestLoggingMiddleware(RequestDelegate next, RequestLoggingOptions options, ILogger<RequestLoggingMiddleware> logger)
    {
        ArgumentNullException.ThrowIfNull(next);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(logger);
        _next = next;
        _options = options;
        _logger = logger;
    }

    /// <summary>
    /// Invokes the middleware for the supplied request.
    /// </summary>
    /// <param name="context">The current HTTP context.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="context"/> is <see langword="null"/>.</exception>
    public async Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (!_logger.IsEnabled(_options.MinimumLevel))
        {
            await _next(context).ConfigureAwait(false);
            return;
        }

        string correlationId = ResolveCorrelationId(context);
        string method = context.Request.Method;
        string path = context.Request.Path.Value ?? string.Empty;

        _logger.Log(
            _options.MinimumLevel,
            "Forge request started {Method} {Path} (correlationId={CorrelationId})",
            method,
            path,
            correlationId);

        var stopwatch = Stopwatch.StartNew();
        try
        {
            await _next(context).ConfigureAwait(false);
        }
        finally
        {
            stopwatch.Stop();
            _logger.Log(
                _options.MinimumLevel,
                "Forge request finished {Method} {Path} -> {StatusCode} in {DurationMs}ms (correlationId={CorrelationId})",
                method,
                path,
                context.Response.StatusCode,
                stopwatch.Elapsed.TotalMilliseconds,
                correlationId);
        }
    }

    private static string ResolveCorrelationId(HttpContext context)
    {
        return context.Items.TryGetValue(CorrelationIdMiddleware.CorrelationIdItemKey, out object? value) && value is string id
            ? id
            : string.Empty;
    }
}
