using FluentValidation;
using FluentValidation.Results;
using Forge.AspNetCore.Builder;
using Forge.AspNetCore.Middleware;
using Forge.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using HttpResults = Microsoft.AspNetCore.Http.Results;

namespace Forge.Validation.Filters;

/// <summary>
/// Endpoint filter that runs the registered FluentValidation validator for every model argument
/// passed to the endpoint. On failure, short-circuits with HTTP <c>422</c> and a populated
/// <see cref="ApiResponse{T}"/> failure envelope.
/// </summary>
public sealed class ValidationEndpointFilter : IEndpointFilter
{
    /// <summary>
    /// Invokes the filter.
    /// </summary>
    /// <param name="context">The endpoint filter context.</param>
    /// <param name="next">The next filter or endpoint delegate.</param>
    /// <returns>An <see cref="IResult"/> on validation failure, otherwise the downstream result.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any argument is <see langword="null"/>.</exception>
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);

        List<ApiError> errors = [];

        foreach (object? argument in context.Arguments)
        {
            if (argument is null)
            {
                continue;
            }

            Type argumentType = argument.GetType();
            Type validatorInterface = typeof(IValidator<>).MakeGenericType(argumentType);
            object? validator = context.HttpContext.RequestServices.GetService(validatorInterface);
            if (validator is not IValidator nonGenericValidator)
            {
                continue;
            }

            Type contextType = typeof(ValidationContext<>).MakeGenericType(argumentType);
            var validationContext = (IValidationContext)Activator.CreateInstance(contextType, argument)!;

            ValidationResult validationResult = await nonGenericValidator
                .ValidateAsync(validationContext, context.HttpContext.RequestAborted)
                .ConfigureAwait(false);

            if (validationResult.IsValid)
            {
                continue;
            }

            foreach (ValidationFailure failure in validationResult.Errors)
            {
                errors.Add(new ApiError(failure.ErrorCode ?? "VALIDATION", failure.ErrorMessage, failure.PropertyName));
            }
        }

        if (errors.Count == 0)
        {
            return await next(context).ConfigureAwait(false);
        }

        ApiMeta meta = BuildMeta(context.HttpContext);
        var envelope = ApiResponse<object?>.Fail(errors, meta);
        return HttpResults.Json(envelope, statusCode: StatusCodes.Status422UnprocessableEntity);
    }

    private static ApiMeta BuildMeta(HttpContext httpContext)
    {
        string correlationId = httpContext.Items.TryGetValue(CorrelationIdMiddleware.CorrelationIdItemKey, out object? value) && value is string id
            ? id
            : string.Empty;

        ForgeOptions? options = httpContext.RequestServices.GetService<ForgeOptions>();

        return new ApiMeta
        {
            CorrelationId = correlationId,
            Timestamp = DateTimeOffset.UtcNow,
            Version = options?.ResponseEnvelope?.Version,
        };
    }
}
