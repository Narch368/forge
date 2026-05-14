namespace Forge.AspNetCore.ProblemDetails.KnownExceptions;

/// <summary>
/// Indicates the operation conflicts with the current state of the resource. Mapped to HTTP
/// <c>409 Conflict</c> with error code <c>CONFLICT</c> by the Forge exception handler.
/// </summary>
public sealed class ConflictException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConflictException"/> class with a generic
    /// message.
    /// </summary>
    public ConflictException()
        : base("The operation conflicts with the current state of the resource.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConflictException"/> class with a specific
    /// message.
    /// </summary>
    /// <param name="message">A description of the conflict.</param>
    public ConflictException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConflictException"/> class with a specific
    /// message and an inner exception.
    /// </summary>
    /// <param name="message">A description of the conflict.</param>
    /// <param name="innerException">The exception that triggered this one.</param>
    public ConflictException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
