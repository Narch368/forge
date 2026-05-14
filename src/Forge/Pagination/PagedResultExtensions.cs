namespace Forge.Pagination;

/// <summary>
/// Provides extension methods for materialising a <see cref="PagedResult{T}"/> from an
/// <see cref="IEnumerable{T}"/> source.
/// </summary>
/// <remarks>
/// An <see cref="IQueryable{T}"/>/EF Core variant is deferred to a future
/// <c>Forge.EntityFrameworkCore</c> package; v1.0 ships the in-memory variant only.
/// </remarks>
public static class PagedResultExtensions
{
    /// <summary>
    /// Materialises a page of items from the supplied source according to the supplied
    /// <see cref="PageRequest"/>.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="source">The full sequence to page over.</param>
    /// <param name="request">The page request describing which slice to produce.</param>
    /// <returns>A populated <see cref="PagedResult{T}"/> for the requested page.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> or <paramref name="request"/> is <see langword="null"/>.</exception>
    public static PagedResult<T> ToPagedResult<T>(this IEnumerable<T> source, PageRequest request)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(request);

        IReadOnlyList<T> materialised = source as IReadOnlyList<T> ?? source.ToArray();
        int take = request.Take;
        int skip = request.Skip;
        int sliceCount = Math.Max(0, Math.Min(take, materialised.Count - skip));

        var page = new T[sliceCount];
        for (int i = 0; i < sliceCount; i++)
        {
            page[i] = materialised[skip + i];
        }

        return new PagedResult<T>
        {
            Items = page,
            Page = request.Page,
            Size = take,
            TotalCount = materialised.Count,
        };
    }
}
