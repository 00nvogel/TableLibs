namespace Foxbyte.Table.AspNetCore;

/// <summary>
/// HTTP request payload for table filter configuration.
/// </summary>
public class FilterPayload
{
    /// <summary>
    /// Array of filter items to apply
    /// </summary>
    public FilterItemPayload[]? Items { get; init; }

    /// <summary>
    /// Logical operator to combine filter items ("and" or "or")
    /// </summary>
    public string? LogicOperator { get; init; }

    /// <summary>
    /// Quick filter value (optional, for simple text search across multiple fields)
    /// </summary>
    public string? QuickFilterValue { get; init; }
}
