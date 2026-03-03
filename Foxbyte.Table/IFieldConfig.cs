using System.Linq.Expressions;

namespace Foxbyte.Table;

/// <summary>
/// Interface for field filter configuration
/// </summary>
/// <typeparam name="ModelT">The model type</typeparam>
public interface IFieldConfig<ModelT>
{
    /// <summary>
    /// Name of the field
    /// </summary>
    public string FieldName { get; }

    /// <summary>
    /// Builds a predicate expression for the given filter item
    /// </summary>
    /// <param name="filter">The filter item</param>
    /// <returns>Expression predicate</returns>
    public Expression<Func<ModelT, bool>> BuildPredicate(FilterItem filter);

    /// <summary>
    /// Bitmask of supported operators for this field
    /// </summary>
    public FilterItemOperator OperatorsMask { get; }

    /// <summary>
    /// Whether sorting is enabled for this field
    /// </summary>
    public bool IsSortable { get; }

    /// <summary>
    /// Applies sorting to the query
    /// </summary>
    /// <param name="query">The query to sort</param>
    /// <param name="direction">Sort direction</param>
    /// <returns>Ordered query</returns>
    /// <exception cref="InvalidOperationException">Thrown when sorting is not configured for this field</exception>
    public IOrderedQueryable<ModelT> ApplySort(IQueryable<ModelT> query, SortDirection direction);
}
