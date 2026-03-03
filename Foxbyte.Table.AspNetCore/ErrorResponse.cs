namespace Foxbyte.Table.AspNetCore;

/// <summary>
/// Standard error response for table controller endpoints
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// Error message describing what went wrong
    /// </summary>
    public required string Error { get; init; }
}
