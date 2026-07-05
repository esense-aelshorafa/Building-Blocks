namespace eSense.PlatformX.BuildingBlocks.Common.Exceptions;

/// <summary>
/// Represents an access denial to a protected resource. Maps to HTTP 403 Forbidden.
/// </summary>
public class UnauthorizedException : Exception
{
    public string ErrorCode { get; }

    public UnauthorizedException(string errorCode, string message)
        : base(message)
    {
        ErrorCode = errorCode;
    }

    public UnauthorizedException(string errorCode, string message, Exception innerException)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}
