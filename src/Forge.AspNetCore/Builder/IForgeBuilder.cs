using System.Text.Json;
using Forge.AspNetCore.ProblemDetails;
using Microsoft.Extensions.DependencyInjection;

namespace Forge.AspNetCore.Builder;

/// <summary>
/// Fluent builder for configuring the Forge ASP.NET Core pipeline.
/// </summary>
/// <remarks>
/// <para>
/// Each <c>Use*</c> method enables a feature and returns the same builder, so calls chain. Each
/// also accepts an optional <see cref="Action{T}"/> for configuring the feature's options; passing
/// <see langword="null"/> uses the feature's defaults.
/// </para>
/// <para>
/// The builder is obtained from
/// <see cref="Registration.ForgeServiceCollectionExtensions.AddForge(IServiceCollection, System.Action{IForgeBuilder}?)"/>
/// — it is not intended to be instantiated by consumers directly.
/// </para>
/// </remarks>
public interface IForgeBuilder
{
    /// <summary>
    /// Gets the underlying <see cref="IServiceCollection"/> so extensions can register their own
    /// services alongside Forge's.
    /// </summary>
    IServiceCollection Services { get; }

    /// <summary>
    /// Enables the standard <c>ApiResponse&lt;T&gt;</c> envelope filter on every endpoint.
    /// </summary>
    /// <param name="configure">Optional callback for customising <see cref="ResponseEnvelopeOptions"/>.</param>
    /// <returns>The same builder, for chaining.</returns>
    IForgeBuilder UseStandardResponseEnvelope(Action<ResponseEnvelopeOptions>? configure = null);

    /// <summary>
    /// Enables the global exception handler that translates exceptions into Forge ProblemDetails
    /// responses.
    /// </summary>
    /// <param name="configure">Optional callback for customising <see cref="ExceptionHandlerOptions"/>.</param>
    /// <returns>The same builder, for chaining.</returns>
    IForgeBuilder UseGlobalExceptionHandler(Action<ExceptionHandlerOptions>? configure = null);

    /// <summary>
    /// Enables the correlation-id middleware: reads the configured header from the incoming
    /// request (or generates a new id when absent) and echoes it on the response.
    /// </summary>
    /// <param name="configure">Optional callback for customising <see cref="CorrelationIdOptions"/>.</param>
    /// <returns>The same builder, for chaining.</returns>
    IForgeBuilder UseCorrelationId(Action<CorrelationIdOptions>? configure = null);

    /// <summary>
    /// Enables structured request/response logging with redaction support.
    /// </summary>
    /// <param name="configure">Optional callback for customising <see cref="RequestLoggingOptions"/>.</param>
    /// <returns>The same builder, for chaining.</returns>
    IForgeBuilder UseRequestLogging(Action<RequestLoggingOptions>? configure = null);

    /// <summary>
    /// Enables RFC-7807 ProblemDetails responses for errors that are not caught by a more
    /// specific handler.
    /// </summary>
    /// <param name="configure">Optional callback for customising <see cref="ProblemDetailsOptions"/>.</param>
    /// <returns>The same builder, for chaining.</returns>
    IForgeBuilder UseProblemDetails(Action<ProblemDetailsOptions>? configure = null);

    /// <summary>
    /// Configures the <see cref="JsonSerializerOptions"/> used by Forge for envelope and
    /// ProblemDetails serialization.
    /// </summary>
    /// <param name="configure">Callback that mutates the shared <see cref="JsonSerializerOptions"/>.</param>
    /// <returns>The same builder, for chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="configure"/> is <see langword="null"/>.</exception>
    IForgeBuilder ConfigureJson(Action<JsonSerializerOptions> configure);

    /// <summary>
    /// Customises the exception-to-ProblemDetails mappings used by the Forge exception handler.
    /// </summary>
    /// <param name="configure">Callback that mutates the shared <see cref="ExceptionMappingRegistry"/>.</param>
    /// <returns>The same builder, for chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="configure"/> is <see langword="null"/>.</exception>
    IForgeBuilder ConfigureExceptionMapping(Action<ExceptionMappingRegistry> configure);
}
