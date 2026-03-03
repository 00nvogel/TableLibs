namespace Foxbyte.Table.AspNetCore;

/// <summary>
/// Presentation layer payload for table requests including filtering, sorting, and pagination.
/// </summary>
public class TableRequestPayload
{
    /// <summary>
    /// Filter configuration with string operators
    /// </summary>
    public FilterPayload? Filter { get; init; }

    /// <summary>
    /// Pagination configuration (required)
    /// </summary>
    public required PaginationPayload Pagination { get; init; }

    /// <summary>
    /// Sort configuration (optional, single field)
    /// </summary>
    public SortPayload? Sort { get; init; }
}
