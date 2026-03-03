namespace Foxbyte.Table;

/// <summary>
/// Logical operator for combining multiple filter conditions
/// </summary>
public enum FilterLogicOperator
{
    /// <summary>
    /// All filter conditions must be true (logical AND)
    /// </summary>
    And,

    /// <summary>
    /// At least one filter condition must be true (logical OR)
    /// </summary>
    Or,
}
