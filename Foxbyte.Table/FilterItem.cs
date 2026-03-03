using System.Text.Json;

namespace Foxbyte.Table;

/// <summary>
/// Represents a single filter condition
/// </summary>
public class FilterItem
{
    /// <summary>
    /// The field name to filter on
    /// </summary>
    public required string Field { get; init; }

    /// <summary>
    /// The value to filter by as a JsonElement for explicit deserialization
    /// </summary>
    public JsonElement? Value { get; init; }

    /// <summary>
    /// The filter operator to apply
    /// </summary>
    public FilterItemOperator Operator { get; init; }
}
