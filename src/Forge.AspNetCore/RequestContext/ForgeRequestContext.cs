using Forge.RequestContext;

namespace Forge.AspNetCore.RequestContext;

/// <summary>
/// Default scoped implementation of <see cref="IRequestContext"/> populated by
/// <see cref="Forge.AspNetCore.Middleware.RequestContextMiddleware"/>.
/// </summary>
/// <remarks>
/// The class is registered as a scoped service. Middleware writes to the mutable properties
/// during request processing; consumers receive the same instance via DI when resolving either
/// <see cref="IRequestContext"/> or <see cref="ForgeRequestContext"/> directly.
/// </remarks>
public sealed class ForgeRequestContext : IRequestContext
{
    /// <inheritdoc />
    public string CorrelationId { get; set; } = string.Empty;

    /// <inheritdoc />
    public DateTimeOffset RequestStartedAt { get; set; }

    /// <inheritdoc />
    public string? IpAddress { get; set; }

    /// <inheritdoc />
    public string? UserAgent { get; set; }

    /// <inheritdoc />
    public string? RequestPath { get; set; }

    /// <inheritdoc />
    public string? HttpMethod { get; set; }
}
