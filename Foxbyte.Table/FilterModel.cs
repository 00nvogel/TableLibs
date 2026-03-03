namespace Foxbyte.Table;

/// <summary>
/// Filter configuration for table queries
/// </summary>
public class FilterModel
{
    /// <summary>
    /// Array of filter items to apply
    /// </summary>
    public FilterItem[] Items { get; init; } = Array.Empty<FilterItem>();

    /// <summary>
    /// Logical operator to combine filter items (AND/OR)
    /// </summary>
    public FilterLogicOperator? LogicOperator { get; init; }

    /// <summary>
    /// Quick filter value for simple text search
    /// </summary>
    public string? QuickFilterValue { get; init; }
}
