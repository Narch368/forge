namespace Forge.Results;

/// <summary>
/// Represents the outcome of an operation that does not produce a value — either successful or
/// failed with an associated <see cref="Forge.Results.Error"/>.
/// </summary>
/// <remarks>
/// <para>
/// Use <see cref="Result"/> for void-returning operations whose failure is expected and should not
/// be modelled as an exception (for example: input validation, business-rule rejection, idempotent
/// "already done" outcomes).
/// </para>
/// <para>
/// A <see cref="Result"/> is either successful (<see cref="IsSuccess"/> is <see langword="true"/>
/// and <see cref="Error"/> equals <see cref="Forge.Results.Error.None"/>) or failed
/// (<see cref="IsFailure"/> is <see langword="true"/> and <see cref="Error"/> describes the failure).
/// </para>
/// <para>
/// An implicit conversion from <see cref="Forge.Results.Error"/> produces a failed result, making
/// it ergonomic to write <c>return Error.NotFound(...);</c> from a method whose return type is
/// <see cref="Result"/>.
/// </para>
/// </remarks>
public readonly record struct Result
{
    private Result(bool isSuccess, Error error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    /// <summary>
    /// Gets a value indicating whether the operation succeeded.
    /// </summary>
    /// <value><see langword="true"/> when the operation succeeded; otherwise, <see langword="false"/>.</value>
    public bool IsSuccess { get; }

    /// <summary>
    /// Gets a value indicating whether the operation failed.
    /// </summary>
    /// <value><see langword="true"/> when the operation failed; otherwise, <see langword="false"/>.</value>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Gets the <see cref="Forge.Results.Error"/> describing the failure. Equals
    /// <see cref="Forge.Results.Error.None"/> when <see cref="IsSuccess"/> is <see langword="true"/>.
    /// </summary>
    /// <value>The failure reason, or <see cref="Forge.Results.Error.None"/> for a successful result.</value>
    public Error Error { get; }

    /// <summary>
    /// Implicitly converts an <see cref="Forge.Results.Error"/> into a failed <see cref="Result"/>.
    /// </summary>
    /// <param name="error">The error to wrap in a failed result.</param>
    /// <returns>A failed <see cref="Result"/> carrying <paramref name="error"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="error"/> is <see langword="null"/>.</exception>
    public static implicit operator Result(Error error) => Failure(error);

    /// <summary>
    /// Creates a successful <see cref="Result"/>.
    /// </summary>
    /// <returns>A new successful <see cref="Result"/>.</returns>
    public static Result Success() => new(true, Forge.Results.Error.None);

    /// <summary>
    /// Creates a failed <see cref="Result"/> carrying the supplied <see cref="Forge.Results.Error"/>.
    /// </summary>
    /// <param name="error">The error describing the failure.</param>
    /// <returns>A new failed <see cref="Result"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="error"/> is <see langword="null"/>.</exception>
    public static Result Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new Result(false, error);
    }
}
