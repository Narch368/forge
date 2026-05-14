using Forge.Responses;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Forge.AspNetCore.EndpointConventions;

/// <summary>
/// OpenAPI metadata helpers that advertise an endpoint's response as the Forge
/// <see cref="ApiResponse{T}"/> envelope.
/// </summary>
public static class ProducesApiResponseConventions
{
    /// <summary>
    /// Declares that the endpoint produces an <see cref="ApiResponse{T}"/> with payload type
    /// <typeparamref name="T"/> on success.
    /// </summary>
    /// <typeparam name="T">The payload type.</typeparam>
    /// <param name="builder">The route handler builder.</param>
    /// <param name="statusCode">The HTTP status code documented for the success response. Defaults to <c>200</c>.</param>
    /// <returns>The same builder, for chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="builder"/> is <see langword="null"/>.</exception>
    public static RouteHandlerBuilder ProducesApiResponse<T>(this RouteHandlerBuilder builder, int statusCode = StatusCodes.Status200OK)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.Produces<ApiResponse<T>>(statusCode);
    }
}
