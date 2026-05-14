using Forge.AspNetCore.Builder;
using Forge.AspNetCore.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Forge.AspNetCore.Registration;

/// <summary>
/// <see cref="IApplicationBuilder"/> extensions for wiring the Forge middleware pipeline.
/// </summary>
public static class ForgeApplicationBuilderExtensions
{
    /// <summary>
    /// Wires the Forge middleware in the canonical order:
    /// <c>CorrelationId → RequestContext → ExceptionHandler → RequestLogging → [user pipeline]</c>.
    /// </summary>
    /// <param name="app">The application builder.</param>
    /// <returns>The same <see cref="IApplicationBuilder"/>, for chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="app"/> is <see langword="null"/>.</exception>
    /// <remarks>
    /// Middleware is only added when the corresponding feature was enabled on the builder. This
    /// is determined by inspecting the <see cref="ForgeOptions"/> registered in
    /// <see cref="ForgeServiceCollectionExtensions.AddForge"/>.
    /// </remarks>
    public static IApplicationBuilder UseForge(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);

        ForgeOptions options = app.ApplicationServices.GetRequiredService<ForgeOptions>();

        if (options.CorrelationId is not null)
        {
            app.UseMiddleware<CorrelationIdMiddleware>(options.CorrelationId);
        }

        app.UseMiddleware<RequestContextMiddleware>();

        if (options.ExceptionHandler is not null)
        {
            app.UseExceptionHandler();
        }

        if (options.RequestLogging is not null)
        {
            app.UseMiddleware<RequestLoggingMiddleware>(options.RequestLogging);
        }

        return app;
    }
}
