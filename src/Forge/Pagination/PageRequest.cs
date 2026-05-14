namespace Forge.Pagination;

/// <summary>
/// Describes a single page of results that a caller is requesting: the page index, the page size,
/// and an optional sort expression.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Size"/> is clamped to the inclusive range
/// [<see cref="MinSize"/>, <see cref="MaxSize"/>] when computed via <see cref="Take"/>, so the
/// caller cannot request more than <see cref="MaxSize"/> items even by supplying a larger value.
/// </para>
/// <para>
/// <see cref="Page"/> is 1-based; the first page is <c>1</c>. A value below <c>1</c> is treated as
/// <c>1</c> when computing <see cref="Skip"/>.
/// </para>
/// </remarks>
public sealed record PageRequest
{
    /// <summary>
    /// The default page size applied when no <see cref="Size"/> is supplied.
    /// </summary>
    public const int DefaultSize = 20;

    /// <summary>
    /// The maximum page size accepted. Values above this are clamped down when computing
    /// <see cref="Take"/>.
    /// </summary>
    public const int MaxSize = 200;

    /// <summary>
    /// The minimum page size accepted. Values below this are clamped up when computing
    /// <see cref="Take"/>.
    /// </summary>
    public const int MinSize = 1;

    /// <summary>
    /// Gets the requested 1-based page index.
    /// </summary>
    /// <value>The page index; defaults to <c>1</c>.</value>
    public int Page { get; init; } = 1;

    /// <summary>
    /// Gets the requested page size, prior to clamping.
    /// </summary>
    /// <value>The page size; defaults to <see cref="DefaultSize"/>.</value>
    public int Size { get; init; } = DefaultSize;

    /// <summary>
    /// Gets the optional sort expression. Format is consumer-defined (for example,
    /// <c>"name,-createdAt"</c> for "name ascending, then createdAt descending").
    /// </summary>
    /// <value>The sort expression, or <see langword="null"/> when not specified.</value>
    public string? Sort { get; init; }

    /// <summary>
    /// Gets the number of items to skip when fetching the requested page from a data source.
    /// </summary>
    /// <value>A non-negative item offset computed from <see cref="Page"/> and <see cref="Take"/>.</value>
    public int Skip => Math.Max(0, (Math.Max(1, Page) - 1) * Take);

    /// <summary>
    /// Gets the effective page size after clamping <see cref="Size"/> to the inclusive range
    /// [<see cref="MinSize"/>, <see cref="MaxSize"/>].
    /// </summary>
    /// <value>The clamped page size.</value>
    public int Take => Math.Clamp(Size, MinSize, MaxSize);
}
