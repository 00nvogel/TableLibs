using System.Text.Json;

namespace Foxbyte.Table.AspNetCore;

/// <summary>
/// HTTP request payload for a single filter condition.
/// </summary>
public class FilterItemPayload
{
    /// <summary>
    /// The field name to filter on
    /// </summary>
    public required string Field { get; init; }

    /// <summary>
    /// The filter value as a JsonElement for explicit deserialization
    /// </summary>
    public JsonElement? Value { get; init; }

    /// <summary>
    /// The operator as a string (e.g., "contains", "equals", ">", etc.)
    /// </summary>
    public required string Operator { get; init; }
}
