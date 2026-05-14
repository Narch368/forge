using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Forge.AspNetCore.HealthChecks;

/// <summary>
/// Endpoint registration for Forge's three standard health-check endpoints.
/// </summary>
public static class ForgeHealthCheckExtensions
{
    /// <summary>
    /// The route pattern of the aggregate health endpoint.
    /// </summary>
    public const string HealthPath = "/health";

    /// <summary>
    /// The route pattern of the readiness endpoint.
    /// </summary>
    public const string ReadinessPath = "/health/ready";

    /// <summary>
    /// The route pattern of the liveness endpoint.
    /// </summary>
    public const string LivenessPath = "/health/live";

    /// <summary>
    /// Maps the three Forge health-check endpoints — <c>/health</c>, <c>/health/ready</c>, and
    /// <c>/health/live</c> — on the supplied route builder.
    /// </summary>
    /// <param name="endpoints">The endpoint route builder.</param>
    /// <returns>The aggregate-health <see cref="IEndpointConventionBuilder"/>, for further configuration.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="endpoints"/> is <see langword="null"/>.</exception>
    public static IEndpointConventionBuilder MapForgeHealthChecks(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        endpoints.MapHealthChecks(ReadinessPath, new HealthCheckOptions
        {
            Predicate = static check => check.Tags.Contains("ready"),
        });

        endpoints.MapHealthChecks(LivenessPath, new HealthCheckOptions
        {
            Predicate = static _ => false,
        });

        return endpoints.MapHealthChecks(HealthPath);
    }
}
