using Forge.AspNetCore.Builder;
using Forge.AspNetCore.Filters;
using Forge.AspNetCore.ProblemDetails;
using Forge.AspNetCore.RequestContext;
using Forge.RequestContext;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Forge.AspNetCore.Registration;

/// <summary>
/// Service-collection extensions for registering Forge with the ASP.NET Core host.
/// </summary>
public static class ForgeServiceCollectionExtensions
{
    /// <summary>
    /// Registers the Forge ASP.NET Core services and lets the caller configure features via a
    /// fluent <see cref="IForgeBuilder"/>.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Optional builder callback. When <see langword="null"/>, all features ship enabled with their defaults.</param>
    /// <returns>The same <see cref="IServiceCollection"/>, for chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> is <see langword="null"/>.</exception>
    public static IServiceCollection AddForge(this IServiceCollection services, Action<IForgeBuilder>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        ForgeOptions options = new();
        ExceptionMappingRegistry exceptionMappings = new();
        ForgeBuilder builder = new(services, options, exceptionMappings);

        if (configure is null)
        {
            builder
                .UseStandardResponseEnvelope()
                .UseGlobalExceptionHandler()
                .UseCorrelationId()
                .UseRequestLogging()
                .UseProblemDetails();
        }
        else
        {
            configure(builder);
        }

        services.AddSingleton(options);
        services.AddSingleton(exceptionMappings);

        services.TryAddScoped<RequestContext.ForgeRequestContext>();
        services.TryAddScoped<IRequestContext>(static sp => sp.GetRequiredService<RequestContext.ForgeRequestContext>());

        if (options.ExceptionHandler is not null)
        {
            services.AddExceptionHandler<ForgeExceptionHandler>();
            services.AddProblemDetails();
        }

        services.AddScoped<ApiResponseEnvelopeFilter>();

        services.AddHealthChecks();

        return services;
    }
}
