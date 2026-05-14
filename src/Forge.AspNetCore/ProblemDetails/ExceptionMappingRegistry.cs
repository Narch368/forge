using Forge.AspNetCore.ProblemDetails.KnownExceptions;

namespace Forge.AspNetCore.ProblemDetails;

/// <summary>
/// Maps exception types to their target HTTP status code and stable error code. Used by the
/// Forge exception handler to translate thrown exceptions into ProblemDetails responses.
/// </summary>
/// <remarks>
/// <para>
/// The registry ships with the default mappings listed in §9.3 of the implementation plan.
/// Consumers can override or add mappings via
/// <see cref="Builder.IForgeBuilder.ConfigureExceptionMapping(System.Action{ExceptionMappingRegistry})"/>.
/// </para>
/// <para>
/// Lookup respects inheritance: when no exact mapping is registered for the thrown type, the
/// registry walks the type hierarchy. If still no match is found, the catch-all mapping
/// (HTTP <c>500</c>, code <c>UNHANDLED</c>) is returned.
/// </para>
/// </remarks>
public sealed class ExceptionMappingRegistry
{
    private static readonly ExceptionMapping FallbackMapping = new(500, "UNHANDLED");

    private readonly Dictionary<Type, ExceptionMapping> _mappings = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="ExceptionMappingRegistry"/> class with the
    /// default Forge mappings registered.
    /// </summary>
    public ExceptionMappingRegistry()
    {
        Register<NotFoundException>(404, "NOT_FOUND");
        Register<ConflictException>(409, "CONFLICT");
        Register<ValidationException>(422, "VALIDATION_FAILED");
        Register<UnauthorizedAccessException>(401, "UNAUTHORIZED");
        Register<OperationCanceledException>(499, "CLIENT_CLOSED_REQUEST");
        Register<TimeoutException>(504, "GATEWAY_TIMEOUT");
        Register<NotImplementedException>(501, "NOT_IMPLEMENTED");
    }

    /// <summary>
    /// Registers (or overrides) the mapping for the supplied exception type.
    /// </summary>
    /// <typeparam name="TException">The exception type to map.</typeparam>
    /// <param name="statusCode">The HTTP status code that should be returned.</param>
    /// <param name="code">The stable error code surfaced in the response envelope.</param>
    /// <returns>The current registry, to allow fluent chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="code"/> is <see langword="null"/>.</exception>
    public ExceptionMappingRegistry Register<TException>(int statusCode, string code)
        where TException : Exception
    {
        ArgumentNullException.ThrowIfNull(code);
        _mappings[typeof(TException)] = new ExceptionMapping(statusCode, code);
        return this;
    }

    /// <summary>
    /// Resolves the mapping for the supplied exception, walking the type hierarchy if needed.
    /// </summary>
    /// <param name="exception">The thrown exception.</param>
    /// <returns>The resolved <see cref="ExceptionMapping"/>; never <see langword="null"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception"/> is <see langword="null"/>.</exception>
    public ExceptionMapping Resolve(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        for (Type? type = exception.GetType(); type is not null; type = type.BaseType)
        {
            if (_mappings.TryGetValue(type, out ExceptionMapping? mapping))
            {
                return mapping;
            }
        }

        return FallbackMapping;
    }
}
