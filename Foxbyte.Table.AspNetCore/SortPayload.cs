namespace Foxbyte.Table.AspNetCore;

/// <summary>
/// HTTP request payload for sort configuration.
/// </summary>
public class SortPayload
{
    /// <summary>
    /// The field name to sort by
    /// </summary>
    public required string Field { get; init; }

    /// <summary>
    /// Sort direction: "asc" or "desc"
    /// </summary>
    public string Direction { get; init; } = "asc";
}
