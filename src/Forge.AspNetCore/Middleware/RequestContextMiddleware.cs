using Forge.AspNetCore.RequestContext;
using Microsoft.AspNetCore.Http;

namespace Forge.AspNetCore.Middleware;

/// <summary>
/// Populates the scoped <see cref="Forge.RequestContext.IRequestContext"/> for the current
/// request from the <see cref="HttpContext"/> and the correlation id resolved by
/// <see cref="CorrelationIdMiddleware"/>.
/// </summary>
public sealed class RequestContextMiddleware
{
    private readonly RequestDelegate _next;

    /// <summary>
    /// Initializes a new instance of the <see cref="RequestContextMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next middleware in the pipeline.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="next"/> is <see langword="null"/>.</exception>
    public RequestContextMiddleware(RequestDelegate next)
    {
        ArgumentNullException.ThrowIfNull(next);
        _next = next;
    }

    /// <summary>
    /// Invokes the middleware for the supplied request.
    /// </summary>
    /// <param name="context">The current HTTP context.</param>
    /// <param name="requestContext">The scoped <see cref="RequestContext.ForgeRequestContext"/> instance to populate.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any argument is <see langword="null"/>.</exception>
    public Task InvokeAsync(HttpContext context, RequestContext.ForgeRequestContext requestContext)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(requestContext);

        requestContext.CorrelationId = context.Items.TryGetValue(CorrelationIdMiddleware.CorrelationIdItemKey, out object? value) && value is string id
            ? id
            : string.Empty;
        requestContext.RequestStartedAt = DateTimeOffset.UtcNow;
        requestContext.IpAddress = context.Connection.RemoteIpAddress?.ToString();
        requestContext.UserAgent = context.Request.Headers.UserAgent.ToString();
        requestContext.RequestPath = context.Request.Path.Value;
        requestContext.HttpMethod = context.Request.Method;

        return _next(context);
    }
}
