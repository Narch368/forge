using Forge.Responses;

namespace Forge.AspNetCore.ProblemDetails.KnownExceptions;

/// <summary>
/// Indicates one or more inputs failed validation. Mapped to HTTP <c>422 Unprocessable Entity</c>
/// with error code <c>VALIDATION_FAILED</c> by the Forge exception handler. The carried
/// <see cref="Errors"/> are surfaced in the response envelope.
/// </summary>
public sealed class ValidationException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class with the
    /// supplied per-field errors.
    /// </summary>
    /// <param name="errors">The list of validation failures to surface to the caller.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="errors"/> is <see langword="null"/>.</exception>
    public ValidationException(IReadOnlyList<ApiError> errors)
        : base("One or more validation errors occurred.")
    {
        ArgumentNullException.ThrowIfNull(errors);
        Errors = errors;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class with a custom
    /// message and the supplied per-field errors.
    /// </summary>
    /// <param name="message">A description of the validation failure.</param>
    /// <param name="errors">The list of validation failures to surface to the caller.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="errors"/> is <see langword="null"/>.</exception>
    public ValidationException(string message, IReadOnlyList<ApiError> errors)
        : base(message)
    {
        ArgumentNullException.ThrowIfNull(errors);
        Errors = errors;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class with no
    /// associated errors.
    /// </summary>
    public ValidationException()
        : base("One or more validation errors occurred.")
    {
        Errors = [];
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class with a message
    /// only.
    /// </summary>
    /// <param name="message">A description of the validation failure.</param>
    public ValidationException(string message)
        : base(message)
    {
        Errors = [];
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class with a message
    /// and an inner exception.
    /// </summary>
    /// <param name="message">A description of the validation failure.</param>
    /// <param name="innerException">The exception that triggered this one.</param>
    public ValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
        Errors = [];
    }

    /// <summary>
    /// Gets the per-field validation failures associated with this exception.
    /// </summary>
    /// <value>A read-only list of <see cref="ApiError"/> entries; never <see langword="null"/>.</value>
    public IReadOnlyList<ApiError> Errors { get; }
}
