using System.Linq.Expressions;

namespace Foxbyte.Table;

/// <summary>
/// Static factory for creating TableConfig builders
/// </summary>
public static class TableConfig
{
    /// <summary>
    /// Creates a new TableConfig builder
    /// </summary>
    /// <typeparam name="ModelT">The model type</typeparam>
    /// <param name="tableName">Name of the table</param>
    /// <returns>A new builder instance</returns>
    public static TableConfig<ModelT>.Builder For<ModelT>(string tableName)
        => new(tableName);
}

/// <summary>
/// Configuration for a table defining filterable fields
/// </summary>
/// <typeparam name="ModelT">The entity/model type</typeparam>
public class TableConfig<ModelT>
{
    /// <summary>
    /// Name of the table
    /// </summary>
    public string TableName { get; private set; }

    private readonly Dictionary<string, IFieldConfig<ModelT>> _fields;
    private readonly Func<string, Expression<Func<ModelT, bool>>>? _quickFilterPredicate;
    private readonly string? _defaultSortField;
    private readonly SortDirection _defaultSortDirection;

    private TableConfig(Builder builder)
    {
        TableName = builder.TableName;
        _fields = new(builder.Fields);
        _quickFilterPredicate = builder.QuickFilterPredicate;
        _defaultSortField = builder.DefaultSortField;
        _defaultSortDirection = builder.DefaultSortDirection;
    }

    /// <summary>
    /// Builds a filtered LINQ query based on the filter model
    /// </summary>
    /// <param name="query">Base query to filter</param>
    /// <param name="filter">Filter configuration</param>
    /// <returns>Filtered query</returns>
    public IQueryable<ModelT> BuildQuery(IQueryable<ModelT> query, FilterModel? filter)
    {
        if (!string.IsNullOrWhiteSpace(filter?.QuickFilterValue) && _quickFilterPredicate != null)
        {
            var quickPredicate = _quickFilterPredicate(filter.QuickFilterValue);
            query = query.Where(quickPredicate);
        }

        if (filter?.Items is null || filter.Items.Length == 0)
            return query;

        var logic = filter.LogicOperator ?? FilterLogicOperator.And;
        var predicates = new List<Expression<Func<ModelT, bool>>>(filter.Items.Length);

        foreach (var item in filter.Items)
        {
            if (item is null)
                continue;
            if (!_fields.TryGetValue(item.Field, out var fieldCfg) || fieldCfg is null)
                throw new UnsupportedFilterException();

            predicates.Add(fieldCfg.BuildPredicate(item));
        }

        if (predicates.Count == 0)
            return query;

        Expression<Func<ModelT, bool>> combined =
            logic == FilterLogicOperator.Or
                ? predicates.Aggregate((a, b) => ExprCombiner.Or(a, b))
                : predicates.Aggregate((a, b) => ExprCombiner.And(a, b));

        return query.Where(combined);
    }

    /// <summary>
    /// Gets the supported filter operators for each field
    /// </summary>
    /// <returns>Dictionary mapping field names to their operator masks</returns>
    public Dictionary<string, FilterItemOperator> GetSupportedFilters()
    {
        var filters = new Dictionary<string, FilterItemOperator>();
        foreach (var field in _fields.Values)
            filters[field.FieldName] = field.OperatorsMask;
        return filters;
    }

    /// <summary>
    /// Checks if quick filter is available for this table
    /// </summary>
    /// <returns>True if quick filter is configured, false otherwise</returns>
    public bool IsQuickFilterAvailable()
    {
        return _quickFilterPredicate != null;
    }

    /// <summary>
    /// Applies sorting to the query. Falls back to default sort if configured and no sort specified.
    /// </summary>
    /// <param name="query">The query to sort</param>
    /// <param name="sort">Sort configuration</param>
    /// <returns>Sorted query, or original query if no sort specified and no default configured</returns>
    /// <exception cref="UnsupportedFilterException">Thrown when the field doesn't support sorting</exception>
    public IQueryable<ModelT> ApplySort(IQueryable<ModelT> query, SortModel? sort)
    {
        var fieldName = sort?.Field ?? _defaultSortField;
        var direction = sort?.Direction ?? _defaultSortDirection;

        if (fieldName == null)
            return query;

        if (!_fields.TryGetValue(fieldName, out var fieldCfg) || !fieldCfg.IsSortable)
            throw new UnsupportedFilterException($"Sorting is not supported for field {fieldName}");

        return fieldCfg.ApplySort(query, direction);
    }

    /// <summary>
    /// Gets the list of sortable field names
    /// </summary>
    /// <returns>Array of field names that support sorting</returns>
    public string[] GetSortableFields()
    {
        return _fields.Values
            .Where(f => f.IsSortable)
            .Select(f => f.FieldName)
            .ToArray();
    }

    /// <summary>
    /// Gets the default sort configuration if configured
    /// </summary>
    /// <returns>Default sort model, or null if not configured</returns>
    public SortModel? GetDefaultSort()
    {
        if (_defaultSortField == null)
            return null;

        return new SortModel
        {
            Field = _defaultSortField,
            Direction = _defaultSortDirection
        };
    }

    /// <summary>
    /// Builder for creating TableConfig instances
    /// </summary>
    public sealed class Builder
    {
        internal string TableName { get; set; }
        internal Dictionary<string, IFieldConfig<ModelT>> Fields { get; } = new();
        internal Func<string, Expression<Func<ModelT, bool>>>? QuickFilterPredicate { get; set; }
        internal string? DefaultSortField { get; set; }
        internal SortDirection DefaultSortDirection { get; set; } = SortDirection.Asc;

        /// <summary>
        /// Creates a new builder
        /// </summary>
        /// <param name="tableName">Name of the table</param>
        public Builder(string tableName)
        {
            TableName = tableName;
        }

        /// <summary>
        /// Adds a field configuration
        /// </summary>
        /// <param name="field">Field configuration to add</param>
        /// <returns>This builder for chaining</returns>
        public Builder WithField(IFieldConfig<ModelT> field)
        {
            Fields[field.FieldName] = field;
            return this;
        }

        /// <summary>
        /// Adds a field configuration and sets it as the default sort field.
        /// The field must have sorting configured via WithSort().
        /// </summary>
        /// <param name="field">Field configuration to add</param>
        /// <param name="direction">Default sort direction</param>
        /// <returns>This builder for chaining</returns>
        /// <exception cref="ArgumentException">Thrown when the field doesn't support sorting</exception>
        public Builder WithDefaultSortField(IFieldConfig<ModelT> field, SortDirection direction = SortDirection.Asc)
        {
            if (!field.IsSortable)
                throw new ArgumentException($"Field '{field.FieldName}' must have sorting configured to be used as default sort", nameof(field));

            Fields[field.FieldName] = field;
            DefaultSortField = field.FieldName;
            DefaultSortDirection = direction;
            return this;
        }

        /// <summary>
        /// Configures quick filter predicate that searches across multiple fields
        /// </summary>
        /// <param name="predicate">Function that takes a search value and returns a filter expression</param>
        /// <returns>This builder for chaining</returns>
        public Builder WithQuickFilter(Func<string, Expression<Func<ModelT, bool>>> predicate)
        {
            QuickFilterPredicate = predicate;
            return this;
        }

        /// <summary>
        /// Builds the table configuration
        /// </summary>
        /// <returns>Configured TableConfig instance</returns>
        public TableConfig<ModelT> Build()
        {
            return new TableConfig<ModelT>(this);
        }
    }
}
