using System.Text.Json;
using Forge.AspNetCore.ProblemDetails;
using Microsoft.Extensions.DependencyInjection;

namespace Forge.AspNetCore.Builder;

/// <summary>
/// Default implementation of <see cref="IForgeBuilder"/>. Aggregates user-supplied configuration
/// into a single <see cref="ForgeOptions"/> instance and registers it as a singleton.
/// </summary>
internal sealed class ForgeBuilder : IForgeBuilder
{
    private readonly ForgeOptions _options;
    private readonly ExceptionMappingRegistry _exceptionMappings;

    public ForgeBuilder(IServiceCollection services, ForgeOptions options, ExceptionMappingRegistry exceptionMappings)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(exceptionMappings);

        Services = services;
        _options = options;
        _exceptionMappings = exceptionMappings;
    }

    public IServiceCollection Services { get; }

    public IForgeBuilder UseStandardResponseEnvelope(Action<ResponseEnvelopeOptions>? configure = null)
    {
        ResponseEnvelopeOptions opts = _options.ResponseEnvelope ?? new ResponseEnvelopeOptions();
        configure?.Invoke(opts);
        _options.ResponseEnvelope = opts;
        return this;
    }

    public IForgeBuilder UseGlobalExceptionHandler(Action<ExceptionHandlerOptions>? configure = null)
    {
        ExceptionHandlerOptions opts = _options.ExceptionHandler ?? new ExceptionHandlerOptions();
        configure?.Invoke(opts);
        _options.ExceptionHandler = opts;
        return this;
    }

    public IForgeBuilder UseCorrelationId(Action<CorrelationIdOptions>? configure = null)
    {
        CorrelationIdOptions opts = _options.CorrelationId ?? new CorrelationIdOptions();
        configure?.Invoke(opts);
        _options.CorrelationId = opts;
        return this;
    }

    public IForgeBuilder UseRequestLogging(Action<RequestLoggingOptions>? configure = null)
    {
        RequestLoggingOptions opts = _options.RequestLogging ?? new RequestLoggingOptions();
        configure?.Invoke(opts);
        _options.RequestLogging = opts;
        return this;
    }

    public IForgeBuilder UseProblemDetails(Action<ProblemDetailsOptions>? configure = null)
    {
        ProblemDetailsOptions opts = _options.ProblemDetails ?? new ProblemDetailsOptions();
        configure?.Invoke(opts);
        _options.ProblemDetails = opts;
        return this;
    }

    public IForgeBuilder ConfigureJson(Action<JsonSerializerOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        JsonSerializerOptions json = _options.Json ?? new JsonSerializerOptions();
        configure(json);
        _options.Json = json;
        return this;
    }

    public IForgeBuilder ConfigureExceptionMapping(Action<ExceptionMappingRegistry> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        configure(_exceptionMappings);
        return this;
    }
}
