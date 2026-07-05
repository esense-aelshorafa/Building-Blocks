namespace eSense.PlatformX.BuildingBlocks.Common.Exceptions;

/// <summary>
/// Represents a validation failure with field-level error details. Maps to HTTP 400 Bad Request.
/// Note: This type may collide with <c>System.ComponentModel.DataAnnotations.ValidationException</c>.
/// Use the full namespace or an alias in consuming projects to disambiguate.
/// </summary>
public class ValidationException : Exception
{
    public string ErrorCode { get; }

    /// <summary>
    /// Field-level validation errors keyed by property name.
    /// </summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(string errorCode, string message)
        : base(message)
    {
        ErrorCode = errorCode;
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(string errorCode, string message, Exception innerException)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(string errorCode, string message, Dictionary<string, string[]> errors)
        : base(message)
    {
        ErrorCode = errorCode;
        Errors = errors ?? new Dictionary<string, string[]>();
    }

    public ValidationException(string errorCode, string message, Dictionary<string, string[]> errors, Exception innerException)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
        Errors = errors ?? new Dictionary<string, string[]>();
    }
}
