using System.Diagnostics.CodeAnalysis;

namespace Forge.Results;

/// <summary>
/// Represents the outcome of an operation that produces a value of type <typeparamref name="T"/> —
/// either successful with a <see cref="Value"/>, or failed with an associated
/// <see cref="Forge.Results.Error"/>.
/// </summary>
/// <typeparam name="T">The type of the success value.</typeparam>
/// <remarks>
/// <para>
/// Use <see cref="Result{T}"/> instead of throwing exceptions for expected failure cases
/// (validation, not-found, business-rule violations). Reserve exceptions for unexpected failures.
/// </para>
/// <para>
/// A <see cref="Result{T}"/> is either successful (<see cref="IsSuccess"/> is <see langword="true"/>
/// and <see cref="Value"/> holds the result) or failed (<see cref="IsFailure"/> is
/// <see langword="true"/> and <see cref="Error"/> describes the failure). The two states are
/// mutually exclusive.
/// </para>
/// <para>
/// Implicit conversions are provided from <typeparamref name="T"/> (producing a successful result)
/// and from <see cref="Forge.Results.Error"/> (producing a failed result), so call sites read as
/// <c>return user;</c> or <c>return Error.NotFound(...)</c>.
/// </para>
/// </remarks>
/// <example>
/// <code language="csharp">
/// public Result&lt;User&gt; GetUser(int id)
/// {
///     var user = _repository.Find(id);
///     if (user is null)
///     {
///         return Error.NotFound("USER_NOT_FOUND", $"User {id} does not exist.");
///     }
///     return user;
/// }
/// </code>
/// </example>
public readonly record struct Result<T>
{
    private Result(bool isSuccess, T? value, Error error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    /// <summary>
    /// Gets a value indicating whether the operation succeeded and <see cref="Value"/> is populated.
    /// </summary>
    /// <value><see langword="true"/> when the operation produced a valid <see cref="Value"/>; otherwise, <see langword="false"/>.</value>
    public bool IsSuccess { get; }

    /// <summary>
    /// Gets a value indicating whether the operation failed.
    /// </summary>
    /// <value><see langword="true"/> when the operation failed; otherwise, <see langword="false"/>.</value>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Gets the success value produced by the operation, or the default of <typeparamref name="T"/>
    /// when the operation failed.
    /// </summary>
    /// <value>The success value when <see cref="IsSuccess"/> is <see langword="true"/>; otherwise <see langword="default"/>.</value>
    public T? Value { get; }

    /// <summary>
    /// Gets the <see cref="Forge.Results.Error"/> describing the failure, or
    /// <see cref="Forge.Results.Error.None"/> when the operation succeeded.
    /// </summary>
    /// <value>The failure reason, or <see cref="Forge.Results.Error.None"/> for a successful result.</value>
    public Error Error { get; }

    /// <summary>
    /// Implicitly converts a value of <typeparamref name="T"/> into a successful <see cref="Result{T}"/>.
    /// </summary>
    /// <param name="value">The value to wrap in a successful result.</param>
    /// <returns>A successful <see cref="Result{T}"/> carrying <paramref name="value"/>.</returns>
    [SuppressMessage("Usage", "CA2225:Operator overloads have named alternates", Justification = "Success(T) is the named alternate for this implicit conversion.")]
    public static implicit operator Result<T>(T value) => Success(value);

    /// <summary>
    /// Implicitly converts an <see cref="Forge.Results.Error"/> into a failed <see cref="Result{T}"/>.
    /// </summary>
    /// <param name="error">The error to wrap in a failed result.</param>
    /// <returns>A failed <see cref="Result{T}"/> carrying <paramref name="error"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="error"/> is <see langword="null"/>.</exception>
    [SuppressMessage("Usage", "CA2225:Operator overloads have named alternates", Justification = "Failure(Error) is the named alternate for this implicit conversion.")]
    public static implicit operator Result<T>(Error error) => Failure(error);

    /// <summary>
    /// Creates a successful <see cref="Result{T}"/> wrapping the supplied value.
    /// </summary>
    /// <param name="value">The success value to wrap.</param>
    /// <returns>A new successful <see cref="Result{T}"/>.</returns>
    public static Result<T> Success(T value) => new(true, value, Forge.Results.Error.None);

    /// <summary>
    /// Creates a failed <see cref="Result{T}"/> carrying the supplied <see cref="Forge.Results.Error"/>.
    /// </summary>
    /// <param name="error">The error describing the failure.</param>
    /// <returns>A new failed <see cref="Result{T}"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="error"/> is <see langword="null"/>.</exception>
    public static Result<T> Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new Result<T>(false, default, error);
    }
}
