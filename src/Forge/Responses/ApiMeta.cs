namespace Forge.Responses;

/// <summary>
/// Carries diagnostic and tracing metadata attached to every <see cref="ApiResponse{T}"/>.
/// </summary>
/// <remarks>
/// <see cref="ApiMeta"/> is intended for clients that need to correlate a response with the
/// originating request (for example, when surfacing a correlation id to an end user in a support
/// flow). All fields are safe to log and safe to display.
/// </remarks>
public sealed record ApiMeta
{
    /// <summary>
    /// Gets the correlation identifier propagated through the request pipeline.
    /// </summary>
    /// <value>The correlation id, or <see cref="string.Empty"/> if not set.</value>
    public string CorrelationId { get; init; } = string.Empty;

    /// <summary>
    /// Gets the UTC timestamp at which the response envelope was constructed.
    /// </summary>
    /// <value>A timestamp expressed as a <see cref="DateTimeOffset"/> in UTC.</value>
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Gets the optional API version string the response was produced under (for example, <c>v1</c>).
    /// </summary>
    /// <value>The version string, or <see langword="null"/> if not set.</value>
    public string? Version { get; init; }
}
