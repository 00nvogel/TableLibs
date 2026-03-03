namespace Foxbyte.Table.AspNetCore;

/// <summary>
/// Response containing general table configuration information
/// </summary>
public class TableConfigResponse
{
    /// <summary>
    /// Supported filter operators per field, keyed by field name
    /// </summary>
    public required Dictionary<string, string[]> Filters { get; init; }

    /// <summary>
    /// Indicates whether quick filters are available for this table
    /// </summary>
    public required bool QuickFilterAvailable { get; init; }

    /// <summary>
    /// List of field names that support sorting
    /// </summary>
    public required string[] SortableFields { get; init; }

    /// <summary>
    /// Default sort configuration, applied when no sort is specified in the request (null if not configured)
    /// </summary>
    public DefaultSortResponse? DefaultSort { get; init; }
}
