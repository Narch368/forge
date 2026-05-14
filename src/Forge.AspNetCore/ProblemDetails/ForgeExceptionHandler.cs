using System.Text.Json;
using Forge.AspNetCore.Builder;
using Forge.AspNetCore.Middleware;
using Forge.AspNetCore.ProblemDetails.KnownExceptions;
using Forge.Responses;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Forge.AspNetCore.ProblemDetails;

/// <summary>
/// Implements <see cref="IExceptionHandler"/> to translate thrown exceptions into the standard
/// Forge response envelope using the configured <see cref="ExceptionMappingRegistry"/>.
/// </summary>
/// <remarks>
/// <para>
/// The handler resolves the mapping for the thrown exception (status code + error code), writes
/// the matching HTTP status, and serializes an <see cref="ApiResponse{T}"/> failure body.
/// </para>
/// <para>
/// For <see cref="ValidationException"/>, the carried per-field
/// <see cref="ValidationException.Errors"/> are surfaced verbatim. For all other exceptions, a
/// single <see cref="ApiError"/> is produced whose message is either the exception message
/// (Development) or a generic message (other environments), per
/// <see cref="Builder.ProblemDetailsOptions.IncludeDetailInDevelopment"/>.
/// </para>
/// </remarks>
public sealed class ForgeExceptionHandler : IExceptionHandler
{
    private static readonly string ForgeVersion = typeof(ForgeExceptionHandler).Assembly.GetName().Version?.ToString(3) ?? "1.0.0";

    private static readonly JsonSerializerOptions DefaultJsonOptions = new(JsonSerializerDefaults.Web);

    private readonly ExceptionMappingRegistry _mappings;
    private readonly ForgeOptions _options;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<ForgeExceptionHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ForgeExceptionHandler"/> class.
    /// </summary>
    /// <param name="mappings">The registry that maps exception types to status/error codes.</param>
    /// <param name="options">The aggregated Forge options.</param>
    /// <param name="environment">The current hosting environment.</param>
    /// <param name="logger">The logger used to record unhandled exceptions.</param>
    /// <exception cref="ArgumentNullException">Thrown when any argument is <see langword="null"/>.</exception>
    public ForgeExceptionHandler(
        ExceptionMappingRegistry mappings,
        ForgeOptions options,
        IHostEnvironment environment,
        ILogger<ForgeExceptionHandler> logger)
    {
        ArgumentNullException.ThrowIfNull(mappings);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(environment);
        ArgumentNullException.ThrowIfNull(logger);

        _mappings = mappings;
        _options = options;
        _environment = environment;
        _logger = logger;
    }

    /// <summary>
    /// Attempts to handle the supplied exception by writing a Forge ProblemDetails response.
    /// </summary>
    /// <param name="httpContext">The current HTTP context.</param>
    /// <param name="exception">The exception thrown by downstream middleware.</param>
    /// <param name="cancellationToken">A token that can cancel the response write.</param>
    /// <returns>A task producing <see langword="true"/> — the handler always claims the exception.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="httpContext"/> or <paramref name="exception"/> is <see langword="null"/>.</exception>
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(exception);

        ExceptionMapping mapping = _mappings.Resolve(exception);

        _logger.LogError(
            exception,
            "Forge handled exception {ExceptionType} -> {StatusCode} {ErrorCode}",
            exception.GetType().FullName,
            mapping.StatusCode,
            mapping.Code);

        IReadOnlyList<ApiError> errors = BuildErrors(exception, mapping);
        ApiMeta meta = BuildMeta(httpContext);
        var response = ApiResponse<object>.Fail(errors, meta);

        httpContext.Response.StatusCode = mapping.StatusCode;
        httpContext.Response.ContentType = "application/json; charset=utf-8";

        await JsonSerializer.SerializeAsync(
            httpContext.Response.Body,
            response,
            _options.Json ?? DefaultJsonOptions,
            cancellationToken).ConfigureAwait(false);

        return true;
    }

    private static ApiMeta BuildMeta(HttpContext httpContext)
    {
        string correlationId = httpContext.Items.TryGetValue(CorrelationIdMiddleware.CorrelationIdItemKey, out object? value) && value is string id
            ? id
            : string.Empty;

        return new ApiMeta
        {
            CorrelationId = correlationId,
            Timestamp = DateTimeOffset.UtcNow,
            Version = ForgeVersion,
        };
    }

    private IReadOnlyList<ApiError> BuildErrors(Exception exception, ExceptionMapping mapping)
    {
        if (exception is ValidationException validation && validation.Errors.Count > 0)
        {
            return validation.Errors;
        }

        bool includeDetail = _options.ProblemDetails?.IncludeDetailInDevelopment ?? true;
        string message = (_environment.IsDevelopment() && includeDetail)
            ? $"{exception.GetType().Name}: {exception.Message}"
            : "An error occurred while processing the request.";

        return [new ApiError(mapping.Code, message)];
    }
}
