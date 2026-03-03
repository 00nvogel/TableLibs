namespace Foxbyte.Table;

/// <summary>
/// Exception thrown when a filter configuration is not supported
/// </summary>
public class UnsupportedFilterException : Exception
{
    /// <summary>
    /// Creates a new UnsupportedFilterException
    /// </summary>
    public UnsupportedFilterException() : base("Unsupported filter configuration")
    {
    }

    /// <summary>
    /// Creates a new UnsupportedFilterException with a custom message
    /// </summary>
    /// <param name="message">The exception message</param>
    public UnsupportedFilterException(string message) : base(message)
    {
    }

    /// <summary>
    /// Creates a new UnsupportedFilterException with a custom message and inner exception
    /// </summary>
    /// <param name="message">The exception message</param>
    /// <param name="innerException">The inner exception</param>
    public UnsupportedFilterException(string message, Exception innerException) : base(message, innerException)
    {
    }
}