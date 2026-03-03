namespace Foxbyte.Table.AspNetCore;

/// <summary>
/// Response containing default sort configuration
/// </summary>
public class DefaultSortResponse
{
    /// <summary>
    /// The field name to sort by
    /// </summary>
    public required string Field { get; init; }

    /// <summary>
    /// Sort direction: "asc" or "desc"
    /// </summary>
    public required string Direction { get; init; }
}
