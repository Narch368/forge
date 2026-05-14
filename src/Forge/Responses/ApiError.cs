namespace Forge.Responses;

/// <summary>
/// Represents a single error entry in an <see cref="ApiResponse{T}"/> wire envelope.
/// </summary>
/// <param name="Code">A stable, screaming-snake-case identifier (for example, <c>USER_NOT_FOUND</c>) suitable for client branching and i18n keys.</param>
/// <param name="Message">A human-readable description of the failure.</param>
/// <param name="Field">The optional name of the input field that caused the error. Populated for validation failures; otherwise <see langword="null"/>.</param>
/// <remarks>
/// <see cref="ApiError"/> is the public-facing, serialization-friendly counterpart of
/// <see cref="Forge.Results.Error"/>. The transport layer is responsible for translating
/// <see cref="Forge.Results.Error"/> instances into <see cref="ApiError"/> entries before
/// returning them to clients.
/// </remarks>
public sealed record ApiError(string Code, string Message, string? Field = null);
