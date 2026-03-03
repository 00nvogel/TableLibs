namespace Foxbyte.Table;

/// <summary>
/// Filter operators for building query predicates. Can be combined using bitwise OR for field configurations.
/// </summary>
[Flags]
public enum FilterItemOperator
{
    /// <summary>
    /// String contains substring
    /// </summary>
    Contains = 1 << 0,

    /// <summary>
    /// String does not contain substring
    /// </summary>
    DoesNotContain = 1 << 1,

    /// <summary>
    /// Typed equality comparison ("equals")
    /// </summary>
    TypedEqual = 1 << 2,

    /// <summary>
    /// Typed inequality comparison ("doesNotEqual")
    /// </summary>
    TypedDoesNotEqual = 1 << 3,

    /// <summary>
    /// String starts with prefix
    /// </summary>
    StartsWith = 1 << 4,

    /// <summary>
    /// String ends with suffix
    /// </summary>
    EndsWith = 1 << 5,

    /// <summary>
    /// Numeric equality ("=")
    /// </summary>
    Equal = 1 << 6,

    /// <summary>
    /// Numeric inequality ("!=")
    /// </summary>
    NotEqual = 1 << 7,

    /// <summary>
    /// Greater than comparison (">")
    /// </summary>
    GreaterThan = 1 << 8,

    /// <summary>
    /// Greater than or equal comparison (">=")
    /// </summary>
    GreaterEqualThan = 1 << 9,

    /// <summary>
    /// Less than comparison ("<")
    /// </summary>
    SmallerThan = 1 << 10,

    /// <summary>
    /// Less than or equal comparison ("<=")
    /// </summary>
    SmallerEqualThan = 1 << 11,

    /// <summary>
    /// Boolean true check ("is")
    /// </summary>
    Is = 1 << 12,

    /// <summary>
    /// Boolean false check ("not")
    /// </summary>
    Not = 1 << 13,

    /// <summary>
    /// Date after comparison
    /// </summary>
    After = 1 << 14,

    /// <summary>
    /// Date on or after comparison
    /// </summary>
    OnOrAfter = 1 << 15,

    /// <summary>
    /// Date before comparison
    /// </summary>
    Before = 1 << 16,

    /// <summary>
    /// Date on or before comparison
    /// </summary>
    OnOrBefore = 1 << 17,

    /// <summary>
    /// Check if value is null or empty
    /// </summary>
    IsEmpty = 1 << 18,

    /// <summary>
    /// Check if value is not null or empty
    /// </summary>
    IsNotEmpty = 1 << 19,

    /// <summary>
    /// Check if value matches any in a list
    /// </summary>
    IsAnyOf = 1 << 20,

    /// <summary>
    /// Common operators for string fields
    /// </summary>
    StringOperators = Contains | DoesNotContain | TypedEqual | TypedDoesNotEqual | StartsWith | EndsWith | IsAnyOf,

    /// <summary>
    /// Common operators for numeric fields
    /// </summary>
    NumericOperators = Equal | NotEqual | GreaterThan | GreaterEqualThan | SmallerThan | SmallerEqualThan,

    /// <summary>
    /// Common operators for boolean fields
    /// </summary>
    BooleanOperators = Is | Not,

    /// <summary>
    /// Common operators for date fields
    /// </summary>
    DateOperators = After | OnOrAfter | Before | OnOrBefore | TypedEqual | TypedDoesNotEqual,

    /// <summary>
    /// Operators for null checking
    /// </summary>
    NullOperators = IsEmpty | IsNotEmpty,
}
