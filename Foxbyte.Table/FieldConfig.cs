using System.Linq.Expressions;
using System.Text.Json;

namespace Foxbyte.Table;

/// <summary>
/// Delegate for creating filter predicates
/// </summary>
/// <typeparam name="ModelT">The model type</typeparam>
/// <typeparam name="FieldT">The field type</typeparam>
/// <param name="value">The value to filter by</param>
/// <returns>Expression predicate for filtering</returns>
public delegate Expression<Func<ModelT, bool>> FieldPredicate<ModelT, FieldT>(FieldT? value);

/// <summary>
/// Static factory for creating FieldConfig builders
/// </summary>
public static class FieldConfig
{
    /// <summary>
    /// Creates a new FieldConfig builder
    /// </summary>
    /// <typeparam name="ModelT">The model type</typeparam>
    /// <typeparam name="FieldT">The field type</typeparam>
    /// <param name="fieldName">Name of the field</param>
    /// <returns>A new builder instance</returns>
    public static FieldConfig<ModelT, FieldT>.Builder For<ModelT, FieldT>(string fieldName)
        => new(fieldName);

    /// <summary>
    /// Creates a new FieldConfig builder with a selector for simplified filter/sort configuration
    /// </summary>
    /// <typeparam name="ModelT">The model type</typeparam>
    /// <typeparam name="FieldT">The field type</typeparam>
    /// <param name="fieldName">Name of the field</param>
    /// <param name="selector">Property selector expression</param>
    /// <returns>A new builder instance</returns>
    public static FieldConfig<ModelT, FieldT>.Builder For<ModelT, FieldT>(
        string fieldName,
        Expression<Func<ModelT, FieldT>> selector)
        => new(fieldName, selector);
}

/// <summary>
/// Configuration for a filterable field
/// </summary>
/// <typeparam name="ModelT">The model type</typeparam>
/// <typeparam name="FieldT">The field type</typeparam>
public class FieldConfig<ModelT, FieldT> : IFieldConfig<ModelT>
{
    /// <summary>
    /// Name of the field
    /// </summary>
    public string FieldName { get; private set; }

    /// <summary>
    /// Bitmask of supported operators for this field
    /// </summary>
    public FilterItemOperator OperatorsMask { get; private set; }

    /// <summary>
    /// Whether sorting is enabled for this field
    /// </summary>
    public bool IsSortable { get; private set; }

    private readonly Dictionary<FilterItemOperator, FieldPredicate<ModelT, FieldT>> _operators;
    private readonly Expression<Func<ModelT, FieldT>>? _sortSelector;

    private FieldConfig(Builder builder)
    {
        FieldName = builder.FieldName;
        _operators = new(builder.Operators);
        _sortSelector = builder.SortSelector;
        IsSortable = _sortSelector != null;

        OperatorsMask = 0;
        foreach (var op in _operators.Keys)
            OperatorsMask |= op;
    }

    /// <summary>
    /// Builds a predicate expression for the given filter item
    /// </summary>
    /// <param name="filter">The filter item</param>
    /// <returns>Expression predicate</returns>
    /// <exception cref="UnsupportedFilterException">Thrown when the operator is not supported</exception>
    /// <exception cref="InvalidFilterValueException">Thrown when the value cannot be converted to the field type</exception>
    public Expression<Func<ModelT, bool>> BuildPredicate(FilterItem filter)
    {
        if (!_operators.TryGetValue(filter.Operator, out var pred) || pred is null)
            throw new UnsupportedFilterException($"Operator {filter.Operator} is not supported for field {FieldName}");

        FieldT? typedValue;
        if (filter.Value.HasValue)
        {
            try
            {
                typedValue = filter.Value.Value.Deserialize<FieldT>();
            }
            catch (JsonException ex)
            {
                throw new InvalidFilterValueException(FieldName, typeof(FieldT), ex);
            }
        }
        else
        {
            typedValue = default;
        }

        return pred(typedValue);
    }

    /// <summary>
    /// Applies sorting to the query
    /// </summary>
    /// <param name="query">The query to sort</param>
    /// <param name="direction">Sort direction</param>
    /// <returns>Ordered query</returns>
    /// <exception cref="InvalidOperationException">Thrown when sorting is not configured for this field</exception>
    public IOrderedQueryable<ModelT> ApplySort(IQueryable<ModelT> query, SortDirection direction)
    {
        if (_sortSelector == null)
            throw new InvalidOperationException($"Sorting is not configured for field {FieldName}");

        return direction == SortDirection.Asc
            ? query.OrderBy(_sortSelector)
            : query.OrderByDescending(_sortSelector);
    }

    /// <summary>
    /// Builder for creating FieldConfig instances
    /// </summary>
    public sealed class Builder
    {
        internal string FieldName { get; set; }
        internal Dictionary<FilterItemOperator, FieldPredicate<ModelT, FieldT>> Operators { get; } = new();
        internal Expression<Func<ModelT, FieldT>>? SortSelector { get; set; }

        private readonly Expression<Func<ModelT, FieldT>>? _selector;

        /// <summary>
        /// Creates a new builder
        /// </summary>
        /// <param name="fieldName">Name of the field</param>
        public Builder(string fieldName)
        {
            FieldName = fieldName;
        }

        /// <summary>
        /// Creates a new builder with a selector for simplified configuration
        /// </summary>
        /// <param name="fieldName">Name of the field</param>
        /// <param name="selector">Property selector expression</param>
        public Builder(string fieldName, Expression<Func<ModelT, FieldT>> selector)
        {
            FieldName = fieldName;
            _selector = selector;
        }

        /// <summary>
        /// Adds a filter operator with its predicate
        /// </summary>
        /// <param name="op">The operator</param>
        /// <param name="predicate">The predicate function</param>
        /// <returns>This builder for chaining</returns>
        public Builder WithFilter(FilterItemOperator op, FieldPredicate<ModelT, FieldT> predicate)
        {
            Operators[op] = predicate;
            return this;
        }

        /// <summary>
        /// Adds a filter operator with a simplified comparison expression.
        /// Requires a selector to be provided in the constructor.
        /// </summary>
        /// <param name="op">The operator</param>
        /// <param name="comparison">Comparison expression taking (fieldValue, filterValue) and returning bool</param>
        /// <returns>This builder for chaining</returns>
        /// <exception cref="InvalidOperationException">Thrown when no selector was provided</exception>
        public Builder WithFilter(FilterItemOperator op, Expression<Func<FieldT, FieldT, bool>> comparison)
        {
            if (_selector == null)
                throw new InvalidOperationException(
                    "Selector required for simplified WithFilter. Use FieldConfig.For(fieldName, selector) constructor.");

            Operators[op] = ComposeFilterPredicate(_selector, comparison);
            return this;
        }

        /// <summary>
        /// Enables sorting for this field using the selector provided in the constructor
        /// </summary>
        /// <returns>This builder for chaining</returns>
        /// <exception cref="InvalidOperationException">Thrown when no selector was provided</exception>
        public Builder WithSort()
        {
            if (_selector == null)
                throw new InvalidOperationException(
                    "Selector required for parameterless WithSort. Use FieldConfig.For(fieldName, selector) constructor.");

            SortSelector = _selector;
            return this;
        }

        /// <summary>
        /// Enables sorting for this field
        /// </summary>
        /// <param name="selector">Property selector expression for sorting</param>
        /// <returns>This builder for chaining</returns>
        public Builder WithSort(Expression<Func<ModelT, FieldT>> selector)
        {
            SortSelector = selector;
            return this;
        }

        /// <summary>
        /// Auto-generates standard filter predicates for the specified operators.
        /// Requires a selector to be provided in the constructor.
        /// Will not overwrite manually defined operators, allowing overrides.
        /// </summary>
        /// <param name="operators">Operators to generate (e.g., FilterItemOperator.StringOperators)</param>
        /// <returns>This builder for chaining</returns>
        /// <exception cref="InvalidOperationException">Thrown when no selector was provided</exception>
        public Builder AutoGenerate(FilterItemOperator operators)
        {
            if (_selector == null)
                throw new InvalidOperationException(
                    "Selector required for AutoGenerate. Use FieldConfig.For(fieldName, selector) constructor.");

            foreach (var op in GetIndividualFlags(operators))
            {
                if (Operators.ContainsKey(op))
                    continue;

                var comparison = StandardPredicateGenerator.Generate<FieldT>(op);
                if (comparison != null)
                    Operators[op] = ComposeFilterPredicate(_selector, comparison);
            }

            return this;
        }

        private static IEnumerable<FilterItemOperator> GetIndividualFlags(FilterItemOperator flags)
        {
            foreach (var op in Enum.GetValues<FilterItemOperator>())
            {
                if (op == 0 || !IsSingleFlag(op))
                    continue;

                if (flags.HasFlag(op))
                    yield return op;
            }
        }

        private static bool IsSingleFlag(FilterItemOperator op)
        {
            var value = (int)op;
            return value != 0 && (value & (value - 1)) == 0;
        }

        /// <summary>
        /// Builds the field configuration
        /// </summary>
        /// <returns>Configured FieldConfig instance</returns>
        public FieldConfig<ModelT, FieldT> Build()
        {
            return new FieldConfig<ModelT, FieldT>(this);
        }

        private static FieldPredicate<ModelT, FieldT> ComposeFilterPredicate(
            Expression<Func<ModelT, FieldT>> selector,
            Expression<Func<FieldT, FieldT, bool>> comparison)
        {
            return (FieldT? filterValue) =>
            {
                var modelParam = selector.Parameters[0];
                var selectorBody = selector.Body;

                var fieldParam = comparison.Parameters[0];
                var valueParam = comparison.Parameters[1];
                var comparisonBody = comparison.Body;

                var replacements = new Dictionary<Expression, Expression>
                {
                    { fieldParam, selectorBody },
                    { valueParam, Expression.Constant(filterValue, typeof(FieldT)) }
                };

                var newBody = new ExpressionReplacer(replacements).Visit(comparisonBody)
                    ?? throw new InvalidOperationException("Expression replacement resulted in null");

                return Expression.Lambda<Func<ModelT, bool>>(newBody, modelParam);
            };
        }

        private sealed class ExpressionReplacer : ExpressionVisitor
        {
            private readonly Dictionary<Expression, Expression> _replacements;

            public ExpressionReplacer(Dictionary<Expression, Expression> replacements)
            {
                _replacements = replacements;
            }

            public override Expression? Visit(Expression? node)
            {
                if (node != null && _replacements.TryGetValue(node, out var replacement))
                    return replacement;

                return base.Visit(node);
            }
        }
    }
}
