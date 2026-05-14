using Forge.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Forge.AspNetCore.Middleware;

/// <summary>
/// Reads the configured correlation-id header from each incoming request (or generates a new
/// id if absent), stores it on the <see cref="HttpContext"/>, and optionally echoes it on the
/// response.
/// </summary>
public sealed class CorrelationIdMiddleware
{
    /// <summary>
    /// The <see cref="HttpContext.Items"/> key under which the resolved correlation id is stored.
    /// </summary>
    public const string CorrelationIdItemKey = "Forge.CorrelationId";

    private readonly RequestDelegate _next;
    private readonly CorrelationIdOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="CorrelationIdMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next middleware in the pipeline.</param>
    /// <param name="options">The correlation-id configuration.</param>
    /// <exception cref="ArgumentNullException">Thrown when any argument is <see langword="null"/>.</exception>
    public CorrelationIdMiddleware(RequestDelegate next, CorrelationIdOptions options)
    {
        ArgumentNullException.ThrowIfNull(next);
        ArgumentNullException.ThrowIfNull(options);
        _next = next;
        _options = options;
    }

    /// <summary>
    /// Invokes the middleware for the supplied request.
    /// </summary>
    /// <param name="context">The current HTTP context.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="context"/> is <see langword="null"/>.</exception>
    public Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        string correlationId = ResolveCorrelationId(context);
        context.Items[CorrelationIdItemKey] = correlationId;

        if (_options.EchoInResponse)
        {
            context.Response.OnStarting(() =>
            {
                context.Response.Headers[_options.HeaderName] = correlationId;
                return Task.CompletedTask;
            });
        }

        return _next(context);
    }

    private static string GenerateCorrelationId()
    {
#if NET9_0_OR_GREATER
        return Guid.CreateVersion7().ToString("N");
#else
        return Guid.NewGuid().ToString("N");
#endif
    }

    private string ResolveCorrelationId(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue(_options.HeaderName, out Microsoft.Extensions.Primitives.StringValues values))
        {
            string? incoming = values.ToString();
            if (!string.IsNullOrWhiteSpace(incoming))
            {
                return incoming;
            }
        }

        return GenerateCorrelationId();
    }
}
