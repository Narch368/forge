namespace Forge.AspNetCore.Builder;

/// <summary>
/// Configures the automatic <c>ApiResponse</c> envelope behaviour applied by the
/// <see cref="Forge.AspNetCore.Filters.ApiResponseEnvelopeFilter"/>.
/// </summary>
public sealed class ResponseEnvelopeOptions
{
    /// <summary>
    /// Gets or sets a value indicating whether the envelope filter is enabled.
    /// </summary>
    /// <value><see langword="true"/> to wrap responses in <c>ApiResponse&lt;T&gt;</c>; <see langword="false"/> to pass responses through unchanged. Defaults to <see langword="true"/>.</value>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets the API version string included in every <c>ApiMeta</c> instance.
    /// </summary>
    /// <value>The version string, or <see langword="null"/> to omit. Defaults to <see langword="null"/>.</value>
    public string? Version { get; set; }
}
