namespace Foxbyte.Table;

/// <summary>
/// Domain service for table operations with filtering support.
/// Contains the table configuration and data source, handles query building and execution.
/// </summary>
/// <typeparam name="TModel">The entity/model type for the table</typeparam>
public abstract class TableService<TModel> where TModel : class
{
    private readonly TableConfig<TModel> _config;
    private readonly IQueryable<TModel> _dataSource;

    /// <summary>
    /// Creates a new table service instance
    /// </summary>
    /// <param name="config">Table configuration defining filterable fields</param>
    /// <param name="dataSource">Data source (typically a DbSet or in-memory collection)</param>
    protected TableService(TableConfig<TModel> config, IQueryable<TModel> dataSource)
    {
        _config = config;
        _dataSource = dataSource;
    }

    /// <summary>
    /// Gets the table configuration
    /// </summary>
    public TableConfig<TModel> Config => _config;

    /// <summary>
    /// Processes a table request and returns paginated, filtered results
    /// </summary>
    /// <param name="request">Table request containing filter and pagination</param>
    /// <returns>Table result with data and pagination metadata</returns>
    public async Task<TableResult<TModel>> QueryAsync(TableRequest request)
    {
        var query = _config.BuildQuery(_dataSource, request.Filter);
        var totalCount = await CountAsync(query);
        query = _config.ApplySort(query, request.Sort);

        var pagination = request.Pagination;
        query = query
            .Skip(pagination.Page * pagination.PageSize)
            .Take(pagination.PageSize);

        var data = await ExecuteQueryAsync(query);

        return new TableResult<TModel>
        {
            Data = data,
            TotalCount = totalCount,
            Page = pagination.Page,
            PageSize = pagination.PageSize,
            TotalPages = pagination.PageSize > 0
                ? (int)Math.Ceiling((double)totalCount / pagination.PageSize)
                : 0
        };
    }

    /// <summary>
    /// Gets the supported filter operators for each field
    /// </summary>
    /// <returns>Dictionary mapping field names to their supported operators</returns>
    public Dictionary<string, FilterItemOperator> GetSupportedFilters()
    {
        return _config.GetSupportedFilters();
    }

    /// <summary>
    /// Checks if quick filter is available for this table
    /// </summary>
    /// <returns>True if quick filter is configured, false otherwise</returns>
    public bool IsQuickFilterAvailable()
    {
        return _config.IsQuickFilterAvailable();
    }

    /// <summary>
    /// Gets the list of sortable field names
    /// </summary>
    /// <returns>Array of field names that support sorting</returns>
    public string[] GetSortableFields()
    {
        return _config.GetSortableFields();
    }

    /// <summary>
    /// Gets the default sort configuration if configured
    /// </summary>
    /// <returns>Default sort model, or null if not configured</returns>
    public SortModel? GetDefaultSort()
    {
        return _config.GetDefaultSort();
    }

    /// <summary>
    /// Counts the total number of items in the query.
    /// Override this to use EF Core's CountAsync() or other data access methods.
    /// </summary>
    /// <param name="query">The query to count</param>
    /// <returns>Total count of items</returns>
    protected abstract Task<int> CountAsync(IQueryable<TModel> query);

    /// <summary>
    /// Executes the query and returns materialized results.
    /// Override this to use EF Core, Dapper, or any other data access method.
    /// </summary>
    /// <param name="query">The query to execute</param>
    /// <returns>Materialized list of results</returns>
    protected abstract Task<List<TModel>> ExecuteQueryAsync(IQueryable<TModel> query);
}
