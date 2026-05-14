using Forge.AspNetCore.Builder;
using Forge.AspNetCore.Middleware;
using Forge.Responses;
using Forge.Results;
using Microsoft.AspNetCore.Http;
using HttpResults = Microsoft.AspNetCore.Http.Results;

namespace Forge.AspNetCore.Filters;

/// <summary>
/// Endpoint filter that wraps endpoint return values in the standard <see cref="ApiResponse{T}"/>
/// envelope. <see cref="Result{T}"/> values are translated into success or failure envelopes
/// depending on their state.
/// </summary>
public sealed class ApiResponseEnvelopeFilter : IEndpointFilter
{
    private readonly ForgeOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApiResponseEnvelopeFilter"/> class.
    /// </summary>
    /// <param name="options">The aggregated Forge options.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="options"/> is <see langword="null"/>.</exception>
    public ApiResponseEnvelopeFilter(ForgeOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options;
    }

    /// <summary>
    /// Invokes the filter, evaluating the endpoint and wrapping its return value.
    /// </summary>
    /// <param name="context">The endpoint filter context.</param>
    /// <param name="next">The downstream endpoint delegate.</param>
    /// <returns>The wrapped response, or the original value when the envelope is disabled.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any argument is <see langword="null"/>.</exception>
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);

        object? result = await next(context).ConfigureAwait(false);

        if (_options.ResponseEnvelope?.Enabled is not true)
        {
            return result;
        }

        ApiMeta meta = BuildMeta(context.HttpContext);

        return result switch
        {
            null => HttpResults.Ok(ApiResponse<object?>.Ok(null, meta)),
            IResult => result,
            _ => WrapValue(result, meta),
        };
    }

    private static IResult WrapValue(object value, ApiMeta meta)
    {
        Type valueType = value.GetType();

        if (valueType.IsGenericType && valueType.GetGenericTypeDefinition() == typeof(Result<>))
        {
            return WrapResult(value, valueType, meta);
        }

        return HttpResults.Ok(WrapAsApiResponse(value, meta));
    }

    private static IResult WrapResult(object resultValue, Type resultType, ApiMeta meta)
    {
        bool isSuccess = (bool)resultType.GetProperty(nameof(Result<int>.IsSuccess))!.GetValue(resultValue)!;
        if (isSuccess)
        {
            object? payload = resultType.GetProperty(nameof(Result<int>.Value))!.GetValue(resultValue);
            return HttpResults.Ok(WrapAsApiResponse(payload, meta));
        }

        var error = (Error)resultType.GetProperty(nameof(Result<int>.Error))!.GetValue(resultValue)!;
        var apiError = new ApiError(error.Code, error.Message);
        int statusCode = StatusCodeFromErrorType(error.Type);

        var failure = ApiResponse<object?>.Fail(apiError, meta);
        return HttpResults.Json(failure, statusCode: statusCode);
    }

    private static object WrapAsApiResponse(object? payload, ApiMeta meta)
    {
        Type payloadType = payload?.GetType() ?? typeof(object);
        Type apiResponseType = typeof(ApiResponse<>).MakeGenericType(payloadType);
        return apiResponseType.GetMethod(nameof(ApiResponse<object>.Ok))!.Invoke(null, [payload, meta])!;
    }

    private static int StatusCodeFromErrorType(ErrorType type) => type switch
    {
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Validation => StatusCodes.Status422UnprocessableEntity,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
        _ => StatusCodes.Status400BadRequest,
    };

    private ApiMeta BuildMeta(HttpContext httpContext)
    {
        string correlationId = httpContext.Items.TryGetValue(CorrelationIdMiddleware.CorrelationIdItemKey, out object? value) && value is string id
            ? id
            : string.Empty;

        return new ApiMeta
        {
            CorrelationId = correlationId,
            Timestamp = DateTimeOffset.UtcNow,
            Version = _options.ResponseEnvelope?.Version,
        };
    }
}
