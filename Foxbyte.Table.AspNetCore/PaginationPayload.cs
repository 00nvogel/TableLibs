namespace Foxbyte.Table.AspNetCore;

/// <summary>
/// Presentation layer payload for pagination configuration
/// </summary>
public class PaginationPayload
{
    /// <summary>
    /// Zero-based page index (first page is 0)
    /// </summary>
    public int Page { get; init; } = 0;

    /// <summary>
    /// Number of items per page (max: 100)
    /// </summary>
    public int PageSize { get; init; } = 50;
}
