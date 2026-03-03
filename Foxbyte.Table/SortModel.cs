namespace Foxbyte.Table;

/// <summary>
/// Sort configuration for table queries (single field)
/// </summary>
public class SortModel
{
    /// <summary>
    /// The field name to sort by
    /// </summary>
    public required string Field { get; init; }

    /// <summary>
    /// The sort direction (ascending or descending)
    /// </summary>
    public SortDirection Direction { get; init; } = SortDirection.Asc;
}
