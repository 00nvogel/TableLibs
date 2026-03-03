using System.Linq.Expressions;

namespace Foxbyte.Table;

/// <summary>
/// Generates standard filter predicates for common field types.
/// </summary>
public static class StandardPredicateGenerator
{
    /// <summary>
    /// Generates a standard predicate for the given operator and field type.
    /// </summary>
    /// <typeparam name="FieldT">The field type</typeparam>
    /// <param name="op">The filter operator</param>
    /// <returns>A comparison expression, or null if the operator is not supported for this type</returns>
    public static Expression<Func<FieldT, FieldT, bool>>? Generate<FieldT>(FilterItemOperator op)
    {
        var fieldType = typeof(FieldT);

        // String operators
        if (fieldType == typeof(string))
            return GenerateStringPredicate<FieldT>(op);

        // Numeric operators
        if (IsNumericType(fieldType))
            return GenerateNumericPredicate<FieldT>(op);

        // Boolean operators
        if (fieldType == typeof(bool))
            return GenerateBooleanPredicate<FieldT>(op);

        // DateTime operators
        if (fieldType == typeof(DateTime) || fieldType == typeof(DateTimeOffset))
            return GenerateDatePredicate<FieldT>(op);

        return null;
    }

    /// <summary>
    /// Gets all operators that can be auto-generated for a given field type.
    /// </summary>
    public static FilterItemOperator GetSupportedOperators<FieldT>()
    {
        var fieldType = typeof(FieldT);

        if (fieldType == typeof(string))
            return FilterItemOperator.StringOperators;

        if (IsNumericType(fieldType))
            return FilterItemOperator.NumericOperators;

        if (fieldType == typeof(bool))
            return FilterItemOperator.BooleanOperators;

        if (fieldType == typeof(DateTime) || fieldType == typeof(DateTimeOffset))
            return FilterItemOperator.DateOperators;

        return 0;
    }

    #region String Predicates

    private static Expression<Func<FieldT, FieldT, bool>>? GenerateStringPredicate<FieldT>(FilterItemOperator op)
    {
        return op switch
        {
            FilterItemOperator.Contains => AsTyped<FieldT>(
                (string field, string value) => value != null && field.ToLower().Contains(value.ToLower())),

            FilterItemOperator.DoesNotContain => AsTyped<FieldT>(
                (string field, string value) => value == null || !field.ToLower().Contains(value.ToLower())),

            FilterItemOperator.StartsWith => AsTyped<FieldT>(
                (string field, string value) => value != null && field.ToLower().StartsWith(value.ToLower())),

            FilterItemOperator.EndsWith => AsTyped<FieldT>(
                (string field, string value) => value != null && field.ToLower().EndsWith(value.ToLower())),

            FilterItemOperator.TypedEqual => AsTyped<FieldT>(
                (string field, string value) =>
                    (field == null && value == null) ||
                    (field != null && value != null && field.ToLower() == value.ToLower())),

            FilterItemOperator.TypedDoesNotEqual => AsTyped<FieldT>(
                (string field, string value) =>
                    (field == null) != (value == null) ||
                    (field != null && value != null && field.ToLower() != value.ToLower())),

            FilterItemOperator.IsEmpty => AsTyped<FieldT>(
                (string field, string _) => string.IsNullOrEmpty(field)),

            FilterItemOperator.IsNotEmpty => AsTyped<FieldT>(
                (string field, string _) => !string.IsNullOrEmpty(field)),

            _ => null
        };
    }

    private static Expression<Func<FieldT, FieldT, bool>>? AsTyped<FieldT>(
        Expression<Func<string, string, bool>> expr)
    {
        if (typeof(FieldT) != typeof(string))
            return null;

        return (Expression<Func<FieldT, FieldT, bool>>)(object)expr;
    }

    #endregion

    #region Numeric Predicates

    private static Expression<Func<FieldT, FieldT, bool>>? GenerateNumericPredicate<FieldT>(FilterItemOperator op)
    {
        return op switch
        {
            FilterItemOperator.Equal => BuildComparison<FieldT>(ExpressionType.Equal),
            FilterItemOperator.NotEqual => BuildComparison<FieldT>(ExpressionType.NotEqual),
            FilterItemOperator.GreaterThan => BuildComparison<FieldT>(ExpressionType.GreaterThan),
            FilterItemOperator.GreaterEqualThan => BuildComparison<FieldT>(ExpressionType.GreaterThanOrEqual),
            FilterItemOperator.SmallerThan => BuildComparison<FieldT>(ExpressionType.LessThan),
            FilterItemOperator.SmallerEqualThan => BuildComparison<FieldT>(ExpressionType.LessThanOrEqual),
            _ => null
        };
    }

    #endregion

    #region Boolean Predicates

    private static Expression<Func<FieldT, FieldT, bool>>? GenerateBooleanPredicate<FieldT>(FilterItemOperator op)
    {
        if (typeof(FieldT) != typeof(bool))
            return null;

        return op switch
        {
            FilterItemOperator.Is => (Expression<Func<FieldT, FieldT, bool>>)(object)
                (Expression<Func<bool, bool, bool>>)((field, value) => field == value),

            FilterItemOperator.Not => (Expression<Func<FieldT, FieldT, bool>>)(object)
                (Expression<Func<bool, bool, bool>>)((field, value) => field != value),

            _ => null
        };
    }

    #endregion

    #region Date Predicates

    private static Expression<Func<FieldT, FieldT, bool>>? GenerateDatePredicate<FieldT>(FilterItemOperator op)
    {
        return op switch
        {
            FilterItemOperator.After => BuildComparison<FieldT>(ExpressionType.GreaterThan),
            FilterItemOperator.OnOrAfter => BuildComparison<FieldT>(ExpressionType.GreaterThanOrEqual),
            FilterItemOperator.Before => BuildComparison<FieldT>(ExpressionType.LessThan),
            FilterItemOperator.OnOrBefore => BuildComparison<FieldT>(ExpressionType.LessThanOrEqual),
            FilterItemOperator.TypedEqual => BuildComparison<FieldT>(ExpressionType.Equal),
            FilterItemOperator.TypedDoesNotEqual => BuildComparison<FieldT>(ExpressionType.NotEqual),
            _ => null
        };
    }

    #endregion

    #region Expression Building Helpers

    private static Expression<Func<FieldT, FieldT, bool>>? BuildComparison<FieldT>(ExpressionType comparisonType)
    {
        var fieldType = typeof(FieldT);

        var fieldParam = Expression.Parameter(fieldType, "field");
        var valueParam = Expression.Parameter(fieldType, "value");

        try
        {
            var comparison = Expression.MakeBinary(comparisonType, fieldParam, valueParam);
            return Expression.Lambda<Func<FieldT, FieldT, bool>>(comparison, fieldParam, valueParam);
        }
        catch (InvalidOperationException)
        {
            // Type doesn't support this comparison operator
            return null;
        }
    }

    private static bool IsNumericType(Type type)
    {
        return type == typeof(int) ||
               type == typeof(long) ||
               type == typeof(short) ||
               type == typeof(byte) ||
               type == typeof(uint) ||
               type == typeof(ulong) ||
               type == typeof(ushort) ||
               type == typeof(sbyte) ||
               type == typeof(float) ||
               type == typeof(double) ||
               type == typeof(decimal);
    }

    #endregion
}
