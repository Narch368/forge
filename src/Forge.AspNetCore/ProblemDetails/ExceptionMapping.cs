namespace Forge.AspNetCore.ProblemDetails;

/// <summary>
/// Describes the transport representation of a mapped exception: the HTTP status code and a
/// stable error code surfaced in the response envelope.
/// </summary>
/// <param name="StatusCode">The HTTP status code to return.</param>
/// <param name="Code">The stable error code surfaced in <c>ApiError.Code</c>.</param>
public sealed record ExceptionMapping(int StatusCode, string Code);
