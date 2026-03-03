namespace Foxbyte.Table.AspNetCore;

/// <summary>
/// Maps between string operator representations and FilterItemOperator enum values.
/// Implement this interface to support different frontend frameworks (MUI, AG Grid, etc.).
/// </summary>
public interface IFilterOperatorMapper
{
    /// <summary>
    /// Converts a string operator to a FilterItemOperator enum value
    /// </summary>
    /// <param name="operatorString">The operator string from the frontend</param>
    /// <returns>The corresponding FilterItemOperator enum value</returns>
    /// <exception cref="ArgumentException">Thrown when the operator string is null or empty</exception>
    /// <exception cref="NotSupportedException">Thrown when the operator string is not recognized</exception>
    FilterItemOperator FromString(string? operatorString);

    /// <summary>
    /// Tries to convert a string operator to a FilterItemOperator enum value
    /// </summary>
    /// <param name="operatorString">The operator string from the frontend</param>
    /// <param name="op">The resulting FilterItemOperator if successful</param>
    /// <returns>True if the conversion succeeded, false otherwise</returns>
    bool TryFromString(string? operatorString, out FilterItemOperator op);

    /// <summary>
    /// Converts a FilterItemOperator enum value to its string representation
    /// </summary>
    /// <param name="op">The operator enum value</param>
    /// <returns>The string representation</returns>
    string ToString(FilterItemOperator op);

    /// <summary>
    /// Converts a FilterItemOperator bitmask to an array of string representations
    /// </summary>
    /// <param name="mask">The operator bitmask</param>
    /// <returns>Array of operator strings corresponding to set bits in the mask</returns>
    string[] MaskToStrings(FilterItemOperator mask);
}
