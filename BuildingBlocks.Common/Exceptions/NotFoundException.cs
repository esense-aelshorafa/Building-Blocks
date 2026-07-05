namespace eSense.PlatformX.BuildingBlocks.Common.Exceptions;

/// <summary>
/// Represents a resource that could not be found. Maps to HTTP 404 Not Found.
/// </summary>
public class NotFoundException : Exception
{
    public string ErrorCode { get; }

    public NotFoundException(string errorCode, string message)
        : base(message)
    {
        ErrorCode = errorCode;
    }

    public NotFoundException(string errorCode, string message, Exception innerException)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }

    /// <summary>
    /// Convenience constructor that builds a standard message from the entity name and its identifier.
    /// Uses error code <c>"NOT_FOUND"</c>.
    /// </summary>
    /// <param name="entityName">The name of the entity type that was not found.</param>
    /// <param name="entityId">The identifier that was looked up.</param>
    public NotFoundException(string entityName, object entityId)
        : base($"{entityName} with id '{entityId}' was not found.")
    {
        ErrorCode = "NOT_FOUND";
    }
}
