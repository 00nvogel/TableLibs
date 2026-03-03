namespace Foxbyte.Table.AspNetCore;

/// <summary>
/// Filter operator mapper using canonical camelCase enum names.
/// Framework-agnostic - frontends adapt to these conventions.
/// </summary>
/// <remarks>
/// Mapping examples:
/// - Contains → "contains"
/// - GreaterThan → "greaterThan"
/// - TypedEqual → "typedEqual"
/// - IsNotEmpty → "isNotEmpty"
/// </remarks>
public class CanonicalFilterOperatorMapper : IFilterOperatorMapper
{
    private readonly Dictionary<string, FilterItemOperator> _fromString;
    private readonly Dictionary<FilterItemOperator, string> _toString;

    public CanonicalFilterOperatorMapper()
    {
        _fromString = new Dictionary<string, FilterItemOperator>(StringComparer.OrdinalIgnoreCase);
        _toString = new Dictionary<FilterItemOperator, string>();

        foreach (var op in Enum.GetValues<FilterItemOperator>())
        {
            if (op == 0 || !IsSingleBit(op))
                continue;

            var name = ToCamelCase(op.ToString());
            _fromString[name] = op;
            _toString[op] = name;
        }
    }

    /// <inheritdoc />
    public FilterItemOperator FromString(string? operatorString)
    {
        if (string.IsNullOrWhiteSpace(operatorString))
            throw new ArgumentException("Operator string is null or empty.", nameof(operatorString));

        if (_fromString.TryGetValue(operatorString, out var op))
            return op;

        throw new NotSupportedException($"Unsupported operator '{operatorString}'.");
    }

    /// <inheritdoc />
    public bool TryFromString(string? operatorString, out FilterItemOperator op)
    {
        op = default;
        return !string.IsNullOrWhiteSpace(operatorString) && _fromString.TryGetValue(operatorString, out op);
    }

    /// <inheritdoc />
    public string ToString(FilterItemOperator op)
    {
        if (_toString.TryGetValue(op, out var str))
            return str;

        throw new NotSupportedException($"Unsupported operator '{op}'.");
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

            if (_toString.TryGetValue(op, out var str))
                result.Add(str);
        }

        return result.ToArray();
    }

    private static bool IsSingleBit(FilterItemOperator value)
    {
        var v = (int)value;
        return v != 0 && (v & (v - 1)) == 0;
    }

    private static string ToCamelCase(string pascalCase)
    {
        if (string.IsNullOrEmpty(pascalCase))
            return pascalCase;

        return char.ToLowerInvariant(pascalCase[0]) + pascalCase[1..];
    }
}
