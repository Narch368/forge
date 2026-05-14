namespace Forge.RequestContext;

/// <summary>
/// Carries per-request metadata (correlation id, timing, caller fingerprint) that downstream
/// services and middleware can resolve via dependency injection without taking a direct
/// dependency on <c>Microsoft.AspNetCore.Http.HttpContext</c>.
/// </summary>
/// <remarks>
/// <para>
/// Implementations are registered as scoped services and populated by the
/// <c>RequestContextMiddleware</c> in <c>Forge.AspNetCore</c>. Resolving <see cref="IRequestContext"/>
/// outside the scope of an HTTP request returns a default instance whose
/// <see cref="CorrelationId"/> is empty.
/// </para>
/// <para>
/// <see cref="IRequestContext"/> lives in the <c>Forge.Abstractions</c> package so downstream
/// packages can depend on the contract without taking a dependency on the full <c>Forge</c>
/// implementation.
/// </para>
/// </remarks>
public interface IRequestContext
{
    /// <summary>
    /// Gets the correlation identifier propagated through the request pipeline.
    /// </summary>
    /// <value>A non-<see langword="null"/> correlation id; <see cref="string.Empty"/> when outside an HTTP request scope.</value>
    string CorrelationId { get; }

    /// <summary>
    /// Gets the UTC instant at which the current request started.
    /// </summary>
    /// <value>The request start time.</value>
    DateTimeOffset RequestStartedAt { get; }

    /// <summary>
    /// Gets the caller's remote IP address, if known.
    /// </summary>
    /// <value>The remote address, or <see langword="null"/> when unavailable.</value>
    string? IpAddress { get; }

    /// <summary>
    /// Gets the caller's <c>User-Agent</c> header value, if present.
    /// </summary>
    /// <value>The user-agent string, or <see langword="null"/> when unavailable.</value>
    string? UserAgent { get; }

    /// <summary>
    /// Gets the request path of the current request.
    /// </summary>
    /// <value>The request path, or <see langword="null"/> when unavailable.</value>
    string? RequestPath { get; }

    /// <summary>
    /// Gets the HTTP method of the current request (for example, <c>GET</c>).
    /// </summary>
    /// <value>The HTTP method, or <see langword="null"/> when unavailable.</value>
    string? HttpMethod { get; }
}
