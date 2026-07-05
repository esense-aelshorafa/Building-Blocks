using eSense.PlatformX.BuildingBlocks.Common.Enums;

namespace eSense.PlatformX.BuildingBlocks.Common.Entities;

/// <summary>
/// Provides information about the currently authenticated user within a request scope.
/// </summary>
public interface ICurrentUser
{
    /// <summary>Gets the unique identifier of the current user.</summary>
    Guid UserId { get; }

    /// <summary>Gets the tenant identifier associated with the current user.</summary>
    Guid TenantId { get; }

    /// <summary>Gets the display name of the current user.</summary>
    string? Name { get; }

    /// <summary>Gets the email address of the current user.</summary>
    string? Email { get; }

    /// <summary>Indicates whether the current user is authenticated.</summary>
    bool IsAuthenticated { get; }

    /// <summary>Gets the roles assigned to the current user.</summary>
    IReadOnlyList<string> Roles => [];
    
    /// <summary>Checks if the current user has a specific permission.</summary>
    bool HasPermission(PermissionType permission) => false;
}
