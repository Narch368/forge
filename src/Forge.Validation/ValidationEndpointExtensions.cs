using Forge.Validation.Filters;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Forge.Validation;

/// <summary>
/// Minimal-API extensions for opting an endpoint into the Forge validation filter.
/// </summary>
public static class ValidationEndpointExtensions
{
    /// <summary>
    /// Adds the Forge <see cref="ValidationEndpointFilter"/> to the supplied endpoint, running
    /// the registered FluentValidation validator for every bound model argument.
    /// </summary>
    /// <param name="builder">The route handler builder.</param>
    /// <returns>The same builder, for chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="builder"/> is <see langword="null"/>.</exception>
    public static RouteHandlerBuilder WithForgeValidation(this RouteHandlerBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.AddEndpointFilter<ValidationEndpointFilter>();
    }
}
