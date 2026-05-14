using Forge.Validation.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace Forge.Validation;

/// <summary>
/// Service-collection extensions that register Forge's FluentValidation integration.
/// </summary>
public static class ForgeValidationServiceCollectionExtensions
{
    /// <summary>
    /// Registers the Forge validation pipeline and lets the caller register
    /// <c>AbstractValidator&lt;T&gt;</c> implementations via the supplied builder.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Callback used to scan assemblies for validators.</param>
    /// <returns>The same <see cref="IServiceCollection"/>, for chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any argument is <see langword="null"/>.</exception>
    public static IServiceCollection AddForgeValidation(this IServiceCollection services, Action<IValidationBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        ValidationBuilder builder = new(services);
        configure(builder);

        services.AddScoped<ValidationEndpointFilter>();

        return services;
    }
}
