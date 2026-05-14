namespace Forge.AspNetCore.ProblemDetails.KnownExceptions;

/// <summary>
/// Indicates the requested resource was not found. Mapped to HTTP <c>404 Not Found</c> with
/// error code <c>NOT_FOUND</c> by the Forge exception handler.
/// </summary>
public sealed class NotFoundException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NotFoundException"/> class with a generic
    /// message.
    /// </summary>
    public NotFoundException()
        : base("The requested resource was not found.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NotFoundException"/> class with a specific
    /// message.
    /// </summary>
    /// <param name="message">A description of the failure.</param>
    public NotFoundException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NotFoundException"/> class with a specific
    /// message and an inner exception.
    /// </summary>
    /// <param name="message">A description of the failure.</param>
    /// <param name="innerException">The exception that triggered this one.</param>
    public NotFoundException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
