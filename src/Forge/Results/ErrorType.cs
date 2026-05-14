namespace Forge.Results;

/// <summary>
/// Classifies the category of a failure represented by an <see cref="Error"/>.
/// </summary>
/// <remarks>
/// The classification is used by transport adapters (for example, the ASP.NET Core
/// exception-to-ProblemDetails mapper) to translate a domain-level <see cref="Error"/>
/// into an appropriate protocol response such as an HTTP status code.
/// </remarks>
public enum ErrorType
{
    /// <summary>Indicates the absence of an error. Used by <see cref="Error.None"/>.</summary>
    None = 0,

    /// <summary>A generic, unclassified failure that does not fit any other category.</summary>
    Failure = 1,

    /// <summary>The operation failed because input did not satisfy validation rules.</summary>
    Validation = 2,

    /// <summary>The requested resource was not found.</summary>
    NotFound = 3,

    /// <summary>The operation conflicts with the current state of the resource.</summary>
    Conflict = 4,

    /// <summary>The caller is authenticated but not authorized for the operation.</summary>
    Forbidden = 5,

    /// <summary>The caller is not authenticated.</summary>
    Unauthorized = 6,
}
