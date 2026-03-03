namespace Foxbyte.Table;

/// <summary>
/// Result of a table query including data and pagination metadata
/// </summary>
/// <typeparam name="TModel">The entity/model type</typeparam>
public class TableResult<TModel>
{
    /// <summary>
    /// The data for the current page
    /// </summary>
    public required List<TModel> Data { get; init; }

    /// <summary>
    /// Total count of items across all pages (before pagination)
    /// </summary>
    public required int TotalCount { get; init; }

    /// <summary>
    /// Zero-based page index of the returned data
    /// </summary>
    public required int Page { get; init; }

    /// <summary>
    /// Number of items per page
    /// </summary>
    public required int PageSize { get; init; }

    /// <summary>
    /// Total number of pages
    /// </summary>
    public required int TotalPages { get; init; }
}
