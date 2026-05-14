using System.Text.Json;

namespace Forge.AspNetCore.Builder;

/// <summary>
/// Aggregates the configured behaviour of the Forge ASP.NET Core pipeline. A single instance is
/// resolved via DI by middleware and filters that need to read user-supplied configuration.
/// </summary>
/// <remarks>
/// Each property mirrors a section of the fluent builder API exposed by
/// <see cref="IForgeBuilder"/>. A property is non-<see langword="null"/> only when the
/// corresponding <c>Use*</c> method has been called on the builder.
/// </remarks>
public sealed class ForgeOptions
{
    /// <summary>
    /// Gets or sets the response-envelope settings, or <see langword="null"/> when
    /// <see cref="IForgeBuilder.UseStandardResponseEnvelope(System.Action{ResponseEnvelopeOptions}?)"/>
    /// was not called.
    /// </summary>
    public ResponseEnvelopeOptions? ResponseEnvelope { get; set; }

    /// <summary>
    /// Gets or sets the global exception handler settings, or <see langword="null"/> when the
    /// feature is not enabled.
    /// </summary>
    public ExceptionHandlerOptions? ExceptionHandler { get; set; }

    /// <summary>
    /// Gets or sets the correlation-id settings, or <see langword="null"/> when the feature is
    /// not enabled.
    /// </summary>
    public CorrelationIdOptions? CorrelationId { get; set; }

    /// <summary>
    /// Gets or sets the request-logging settings, or <see langword="null"/> when the feature is
    /// not enabled.
    /// </summary>
    public RequestLoggingOptions? RequestLogging { get; set; }

    /// <summary>
    /// Gets or sets the ProblemDetails settings, or <see langword="null"/> when the feature is
    /// not enabled.
    /// </summary>
    public ProblemDetailsOptions? ProblemDetails { get; set; }

    /// <summary>
    /// Gets or sets the JSON serializer configuration applied to envelope and ProblemDetails
    /// payloads, or <see langword="null"/> to use the framework defaults.
    /// </summary>
    public JsonSerializerOptions? Json { get; set; }
}
