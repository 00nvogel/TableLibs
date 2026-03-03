namespace Foxbyte.Table.AspNetCore;

/// <summary>
/// Filter operator mapper for MUI DataGrid operator strings.
/// </summary>
/// <remarks>
/// Maps MUI DataGrid operator strings to FilterItemOperator enum values.
/// Use this mapper when your frontend uses MUI DataGrid.
/// </remarks>
public class MuiFilterOperatorMapper : IFilterOperatorMapper
{
    private static readonly IReadOnlyDictionary<string, FilterItemOperator> FromStringMap =
        new Dictionary<string, FilterItemOperator>(StringComparer.Ordinal)
        {
            ["contains"] = FilterItemOperator.Contains,
            ["doesNotContain"] = FilterItemOperator.DoesNotContain,
            ["equals"] = FilterItemOperator.TypedEqual,
            ["doesNotEqual"] = FilterItemOperator.TypedDoesNotEqual,
            ["startsWith"] = FilterItemOperator.StartsWith,
            ["endsWith"] = FilterItemOperator.EndsWith,

            ["="] = FilterItemOperator.Equal,
            ["!="] = FilterItemOperator.NotEqual,
            [">"] = FilterItemOperator.GreaterThan,
            [">="] = FilterItemOperator.GreaterEqualThan,
            ["<"] = FilterItemOperator.SmallerThan,
            ["<="] = FilterItemOperator.SmallerEqualThan,

            ["is"] = FilterItemOperator.Is,
            ["not"] = FilterItemOperator.Not,

            ["after"] = FilterItemOperator.After,
            ["onOrAfter"] = FilterItemOperator.OnOrAfter,
            ["before"] = FilterItemOperator.Before,
            ["onOrBefore"] = FilterItemOperator.OnOrBefore,

            ["isEmpty"] = FilterItemOperator.IsEmpty,
            ["isNotEmpty"] = FilterItemOperator.IsNotEmpty,

            ["isAnyOf"] = FilterItemOperator.IsAnyOf,
        };

    private static readonly IReadOnlyDictionary<FilterItemOperator, string> ToStringMap =
        FromStringMap.ToDictionary(kvp => kvp.Value, kvp => kvp.Key);

    /// <inheritdoc />
    public FilterItemOperator FromString(string? operatorString)
    {
        if (string.IsNullOrWhiteSpace(operatorString))
            throw new ArgumentException("Operator string is null or empty.", nameof(operatorString));

        if (FromStringMap.TryGetValue(operatorString, out var op))
            return op;

        throw new NotSupportedException($"Unsupported MUI operator '{operatorString}'.");
    }

    /// <inheritdoc />
    public bool TryFromString(string? operatorString, out FilterItemOperator op)
    {
        op = default;
        return !string.IsNullOrWhiteSpace(operatorString) && FromStringMap.TryGetValue(operatorString, out op);
    }

    /// <inheritdoc />
    public string ToString(FilterItemOperator op)
    {
        if (ToStringMap.TryGetValue(op, out var str))
            return str;

        throw new NotSupportedException($"No MUI mapping for operator '{op}'.");
    }

    /// <inheritdoc />
    public string[] MaskToStrings(FilterItemOperator mask)
    {
        if (mask == 0)
            return Array.Empty<string>();

        var result = new List<string>();

        foreach (var op in Enum.GetValues<FilterItemOperator>())
        {
            if (op == 0 || !IsSingleBit(op))
                continue;

            if ((mask & op) != op)
                continue;

            if (ToStringMap.TryGetValue(op, out var str))
                result.Add(str);
        }

        return result.ToArray();
    }

    private static bool IsSingleBit(FilterItemOperator value)
    {
        var v = (int)value;
        return v != 0 && (v & (v - 1)) == 0;
    }
}
