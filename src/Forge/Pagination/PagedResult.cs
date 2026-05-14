namespace Forge.Pagination;

/// <summary>
/// Represents a single page of results returned to the caller, alongside the metadata required
/// to navigate to adjacent pages.
/// </summary>
/// <typeparam name="T">The type of each item in the page.</typeparam>
/// <remarks>
/// <see cref="TotalPages"/>, <see cref="HasNext"/>, and <see cref="HasPrev"/> are derived from the
/// other properties and are recomputed on every access.
/// </remarks>
public sealed record PagedResult<T>
{
    /// <summary>
    /// Gets the items contained in this page.
    /// </summary>
    /// <value>A read-only list of items; never <see langword="null"/>.</value>
    public IReadOnlyList<T> Items { get; init; } = [];

    /// <summary>
    /// Gets the 1-based page index that produced these items.
    /// </summary>
    /// <value>The page index.</value>
    public int Page { get; init; }

    /// <summary>
    /// Gets the (clamped) page size used to produce these items.
    /// </summary>
    /// <value>The effective page size.</value>
    public int Size { get; init; }

    /// <summary>
    /// Gets the total number of items matching the underlying query, across all pages.
    /// </summary>
    /// <value>The total item count.</value>
    public long TotalCount { get; init; }

    /// <summary>
    /// Gets the total number of pages, computed as <see cref="TotalCount"/> divided by
    /// <see cref="Size"/>, rounded up.
    /// </summary>
    /// <value>The total page count, or <c>0</c> when <see cref="Size"/> is not positive.</value>
    public int TotalPages => Size > 0 ? (int)Math.Ceiling(TotalCount / (double)Size) : 0;

    /// <summary>
    /// Gets a value indicating whether a page after this one exists.
    /// </summary>
    /// <value><see langword="true"/> when <see cref="Page"/> is less than <see cref="TotalPages"/>; otherwise, <see langword="false"/>.</value>
    public bool HasNext => Page < TotalPages;

    /// <summary>
    /// Gets a value indicating whether a page before this one exists.
    /// </summary>
    /// <value><see langword="true"/> when <see cref="Page"/> is greater than <c>1</c>; otherwise, <see langword="false"/>.</value>
    public bool HasPrev => Page > 1;

    /// <summary>
    /// Creates an empty <see cref="PagedResult{T}"/> for the supplied page request.
    /// </summary>
    /// <param name="request">The originating <see cref="PageRequest"/> whose <see cref="PageRequest.Page"/> and <see cref="PageRequest.Take"/> are echoed in the empty result.</param>
    /// <returns>An empty paged result with <see cref="TotalCount"/> set to <c>0</c>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="request"/> is <see langword="null"/>.</exception>
    public static PagedResult<T> Empty(PageRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return new PagedResult<T>
        {
            Items = [],
            Page = request.Page,
            Size = request.Take,
            TotalCount = 0,
        };
    }
}
