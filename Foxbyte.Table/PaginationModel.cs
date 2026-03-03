namespace Foxbyte.Table;

/// <summary>
/// Pagination configuration for table queries. Uses zero-based page indexing.
/// </summary>
public class PaginationModel
{
    private int _pageSize = 50;

    /// <summary>
    /// Zero-based page index (first page is 0)
    /// </summary>
    public int Page { get; init; } = 0;

    /// <summary>
    /// Number of items per page (default: 50, max: 100)
    /// </summary>
    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = Math.Clamp(value, 1, 100);
    }
}
