namespace Forge.Results;

/// <summary>
/// Represents a domain-level failure with a stable machine-readable code, a human-readable message,
/// and a classification (<see cref="ErrorType"/>).
/// </summary>
/// <param name="Code">A stable, screaming-snake-case identifier (for example, <c>USER_NOT_FOUND</c>) suitable for client branching and i18n keys.</param>
/// <param name="Message">A human-readable description of the failure intended for developers, logs, and (after localization) end users.</param>
/// <param name="Type">The category of failure, used to map the error onto a transport response.</param>
/// <remarks>
/// <para>
/// <see cref="Error"/> is the failure half of <see cref="Result"/> and <see cref="Result{T}"/>.
/// Prefer the static factory methods (<see cref="NotFound"/>, <see cref="Validation"/>, etc.)
/// over the primary constructor — they assign the correct <see cref="ErrorType"/>.
/// </para>
/// <para>
/// The sentinel value <see cref="None"/> represents the "no error" state used by successful results.
/// </para>
/// </remarks>
public sealed record Error(string Code, string Message, ErrorType Type)
{
    /// <summary>
    /// A sentinel value representing the absence of an error. Used by successful <see cref="Result"/>
    /// and <see cref="Result{T}"/> instances.
    /// </summary>
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.None);

    /// <summary>
    /// Creates an <see cref="Error"/> classified as <see cref="ErrorType.NotFound"/>.
    /// </summary>
    /// <param name="code">A stable, screaming-snake-case identifier for the failure.</param>
    /// <param name="message">A human-readable description of the failure.</param>
    /// <returns>A new <see cref="Error"/> with <see cref="Type"/> set to <see cref="ErrorType.NotFound"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="code"/> or <paramref name="message"/> is <see langword="null"/>.</exception>
    public static Error NotFound(string code, string message)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(message);
        return new Error(code, message, ErrorType.NotFound);
    }

    /// <summary>
    /// Creates an <see cref="Error"/> classified as <see cref="ErrorType.Validation"/>.
    /// </summary>
    /// <param name="code">A stable, screaming-snake-case identifier for the failure.</param>
    /// <param name="message">A human-readable description of the failure.</param>
    /// <returns>A new <see cref="Error"/> with <see cref="Type"/> set to <see cref="ErrorType.Validation"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="code"/> or <paramref name="message"/> is <see langword="null"/>.</exception>
    public static Error Validation(string code, string message)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(message);
        return new Error(code, message, ErrorType.Validation);
    }

    /// <summary>
    /// Creates an <see cref="Error"/> classified as <see cref="ErrorType.Conflict"/>.
    /// </summary>
    /// <param name="code">A stable, screaming-snake-case identifier for the failure.</param>
    /// <param name="message">A human-readable description of the failure.</param>
    /// <returns>A new <see cref="Error"/> with <see cref="Type"/> set to <see cref="ErrorType.Conflict"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="code"/> or <paramref name="message"/> is <see langword="null"/>.</exception>
    public static Error Conflict(string code, string message)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(message);
        return new Error(code, message, ErrorType.Conflict);
    }

    /// <summary>
    /// Creates an <see cref="Error"/> classified as <see cref="ErrorType.Forbidden"/>.
    /// </summary>
    /// <param name="code">A stable, screaming-snake-case identifier for the failure.</param>
    /// <param name="message">A human-readable description of the failure.</param>
    /// <returns>A new <see cref="Error"/> with <see cref="Type"/> set to <see cref="ErrorType.Forbidden"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="code"/> or <paramref name="message"/> is <see langword="null"/>.</exception>
    public static Error Forbidden(string code, string message)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(message);
        return new Error(code, message, ErrorType.Forbidden);
    }

    /// <summary>
    /// Creates an <see cref="Error"/> classified as <see cref="ErrorType.Unauthorized"/>.
    /// </summary>
    /// <param name="code">A stable, screaming-snake-case identifier for the failure.</param>
    /// <param name="message">A human-readable description of the failure.</param>
    /// <returns>A new <see cref="Error"/> with <see cref="Type"/> set to <see cref="ErrorType.Unauthorized"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="code"/> or <paramref name="message"/> is <see langword="null"/>.</exception>
    public static Error Unauthorized(string code, string message)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(message);
        return new Error(code, message, ErrorType.Unauthorized);
    }

    /// <summary>
    /// Creates a generic <see cref="Error"/> classified as <see cref="ErrorType.Failure"/>.
    /// </summary>
    /// <param name="code">A stable, screaming-snake-case identifier for the failure.</param>
    /// <param name="message">A human-readable description of the failure.</param>
    /// <returns>A new <see cref="Error"/> with <see cref="Type"/> set to <see cref="ErrorType.Failure"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="code"/> or <paramref name="message"/> is <see langword="null"/>.</exception>
    public static Error Failure(string code, string message)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(message);
        return new Error(code, message, ErrorType.Failure);
    }
}
