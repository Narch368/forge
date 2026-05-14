namespace Forge.AspNetCore.Builder;

/// <summary>
/// Configures the correlation-id middleware installed by
/// <see cref="IForgeBuilder.UseCorrelationId(System.Action{CorrelationIdOptions}?)"/>.
/// </summary>
public sealed class CorrelationIdOptions
{
    /// <summary>
    /// The default header name used to propagate the correlation id.
    /// </summary>
    public const string DefaultHeaderName = "X-Correlation-Id";

    /// <summary>
    /// Gets or sets the HTTP header name used to read and emit the correlation id.
    /// </summary>
    /// <value>The header name. Defaults to <see cref="DefaultHeaderName"/>.</value>
    public string HeaderName { get; set; } = DefaultHeaderName;

    /// <summary>
    /// Gets or sets a value indicating whether the correlation id is echoed back to the caller
    /// on the response.
    /// </summary>
    /// <value><see langword="true"/> to echo the correlation id in the response header; otherwise, <see langword="false"/>. Defaults to <see langword="true"/>.</value>
    public bool EchoInResponse { get; set; } = true;
}
