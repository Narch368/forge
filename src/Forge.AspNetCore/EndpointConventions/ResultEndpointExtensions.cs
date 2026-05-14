using Forge.AspNetCore.Filters;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Forge.AspNetCore.EndpointConventions;

/// <summary>
/// Minimal-API extensions for opting an endpoint into the Forge response envelope.
/// </summary>
public static class ResultEndpointExtensions
{
    /// <summary>
    /// Adds the <see cref="ApiResponseEnvelopeFilter"/> to the supplied endpoint, wrapping its
    /// return value in the standard <c>ApiResponse&lt;T&gt;</c> envelope.
    /// </summary>
    /// <param name="builder">The route handler builder.</param>
    /// <returns>The same builder, for chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="builder"/> is <see langword="null"/>.</exception>
    public static RouteHandlerBuilder WithApiResponseEnvelope(this RouteHandlerBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.AddEndpointFilter<ApiResponseEnvelopeFilter>();
    }
}
