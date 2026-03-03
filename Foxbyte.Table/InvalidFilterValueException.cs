namespace Foxbyte.Table;

/// <summary>
/// Exception thrown when a filter value cannot be converted to the expected field type
/// </summary>
public class InvalidFilterValueException : Exception
{
    /// <summary>
    /// The name of the field with the invalid value
    /// </summary>
    public string FieldName { get; }

    /// <summary>
    /// The expected type for the field value
    /// </summary>
    public Type ExpectedType { get; }

    /// <summary>
    /// Creates a new InvalidFilterValueException
    /// </summary>
    /// <param name="fieldName">The name of the field with the invalid value</param>
    /// <param name="expectedType">The expected type for the field value</param>
    public InvalidFilterValueException(string fieldName, Type expectedType)
        : base($"Invalid value type for field '{fieldName}': expected {expectedType.Name}")
    {
        FieldName = fieldName;
        ExpectedType = expectedType;
    }

    /// <summary>
    /// Creates a new InvalidFilterValueException with an inner exception
    /// </summary>
    /// <param name="fieldName">The name of the field with the invalid value</param>
    /// <param name="expectedType">The expected type for the field value</param>
    /// <param name="innerException">The deserialization exception that caused this error</param>
    public InvalidFilterValueException(string fieldName, Type expectedType, Exception innerException)
        : base($"Invalid value type for field '{fieldName}': expected {expectedType.Name}", innerException)
    {
        FieldName = fieldName;
        ExpectedType = expectedType;
    }
}
