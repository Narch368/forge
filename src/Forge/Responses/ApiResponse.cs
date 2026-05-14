namespace Forge.Responses;

/// <summary>
/// The standard wire envelope returned by every Forge endpoint, parameterised by the success
/// payload type.
/// </summary>
/// <typeparam name="T">The type of the success payload carried in <see cref="Data"/>.</typeparam>
/// <remarks>
/// <para>
/// On success: <see cref="Success"/> is <see langword="true"/>, <see cref="Data"/> holds the
/// payload, and <see cref="Errors"/> is empty.
/// </para>
/// <para>
/// On failure: <see cref="Success"/> is <see langword="false"/>, <see cref="Data"/> is
/// <see langword="null"/>, and <see cref="Errors"/> contains one or more <see cref="ApiError"/>
/// entries.
/// </para>
/// <para>
/// <see cref="Meta"/> is populated on every response with at least a correlation id and a UTC
/// timestamp.
/// </para>
/// </remarks>
public sealed record ApiResponse<T>
{
    /// <summary>
    /// Gets a value indicating whether the operation succeeded.
    /// </summary>
    /// <value><see langword="true"/> when <see cref="Data"/> is populated and <see cref="Errors"/> is empty; otherwise, <see langword="false"/>.</value>
    public bool Success { get; init; }

    /// <summary>
    /// Gets the success payload, or <see langword="null"/> when the operation failed.
    /// </summary>
    /// <value>The payload value when <see cref="Success"/> is <see langword="true"/>; otherwise <see langword="null"/>.</value>
    public T? Data { get; init; }

    /// <summary>
    /// Gets the list of errors describing why the operation failed. Empty on success.
    /// </summary>
    /// <value>A read-only list of <see cref="ApiError"/> entries; never <see langword="null"/>.</value>
    public IReadOnlyList<ApiError> Errors { get; init; } = [];

    /// <summary>
    /// Gets the diagnostic and tracing metadata associated with the response.
    /// </summary>
    /// <value>An <see cref="ApiMeta"/> instance; never <see langword="null"/>.</value>
    public ApiMeta Meta { get; init; } = new();

    /// <summary>
    /// Creates a successful <see cref="ApiResponse{T}"/> wrapping the supplied data.
    /// </summary>
    /// <param name="data">The success payload.</param>
    /// <param name="meta">Optional metadata. A default <see cref="ApiMeta"/> is used when <see langword="null"/>.</param>
    /// <returns>A new successful <see cref="ApiResponse{T}"/>.</returns>
    public static ApiResponse<T> Ok(T data, ApiMeta? meta = null) => new()
    {
        Success = true,
        Data = data,
        Errors = [],
        Meta = meta ?? new ApiMeta(),
    };

    /// <summary>
    /// Creates a failed <see cref="ApiResponse{T}"/> carrying the supplied errors.
    /// </summary>
    /// <param name="errors">One or more errors describing the failure.</param>
    /// <param name="meta">Optional metadata. A default <see cref="ApiMeta"/> is used when <see langword="null"/>.</param>
    /// <returns>A new failed <see cref="ApiResponse{T}"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="errors"/> is <see langword="null"/>.</exception>
    public static ApiResponse<T> Fail(IReadOnlyList<ApiError> errors, ApiMeta? meta = null)
    {
        ArgumentNullException.ThrowIfNull(errors);
        return new ApiResponse<T>
        {
            Success = false,
            Data = default,
            Errors = errors,
            Meta = meta ?? new ApiMeta(),
        };
    }

    /// <summary>
    /// Creates a failed <see cref="ApiResponse{T}"/> carrying a single error.
    /// </summary>
    /// <param name="error">The error describing the failure.</param>
    /// <param name="meta">Optional metadata. A default <see cref="ApiMeta"/> is used when <see langword="null"/>.</param>
    /// <returns>A new failed <see cref="ApiResponse{T}"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="error"/> is <see langword="null"/>.</exception>
    public static ApiResponse<T> Fail(ApiError error, ApiMeta? meta = null)
    {
        ArgumentNullException.ThrowIfNull(error);
        return Fail([error], meta);
    }
}
