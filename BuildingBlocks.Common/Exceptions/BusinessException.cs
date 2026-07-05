namespace eSense.PlatformX.BuildingBlocks.Common.Exceptions;

/// <summary>
/// Represents a business rule violation. Maps to HTTP 422 Unprocessable Entity.
/// </summary>
public class BusinessException : Exception
{
    public string ErrorCode { get; }

    public BusinessException(string errorCode, string message)
        : base(message)
    {
        ErrorCode = errorCode;
    }

    public BusinessException(string errorCode, string message, Exception innerException)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}
