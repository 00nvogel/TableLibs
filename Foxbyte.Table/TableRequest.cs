namespace Foxbyte.Table;

/// <summary>
/// Request wrapper for table operations including filtering, sorting, and pagination.
/// </summary>
public class TableRequest
{
    /// <summary>
    /// Filter configuration
    /// </summary>
    public FilterModel? Filter { get; init; }

    /// <summary>
    /// Pagination configuration (required)
    /// </summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>
    /// Sort configuration (optional, single field)
    /// </summary>
    public SortModel? Sort { get; init; }
}
