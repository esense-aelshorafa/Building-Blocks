using System.Security.Claims;
using eSense.PlatformX.BuildingBlocks.Common.Entities;
using eSense.PlatformX.BuildingBlocks.Common.Enums;
using Microsoft.AspNetCore.Http;

namespace eSense.PlatformX.BuildingBlocks.Security.Authorization;

public sealed class CurrentUser : ICurrentUser
{
    private const string PermissionsClaim = "permissions";
    private const string SuperAdminClaim = "is_super_admin";

    private readonly ClaimsPrincipal? _principal;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
        _principal = httpContextAccessor.HttpContext?.User;
    }

    public bool IsAuthenticated =>
        _principal?.Identity?.IsAuthenticated is true;

    public Guid UserId =>
        Guid.TryParse(_principal?.FindFirstValue("sub"), out var id) ? id : Guid.Empty;

    public Guid TenantId
    {
        get
        {
            if (Guid.TryParse(_principal?.FindFirstValue("tenant_id"), out var claimId) && claimId != Guid.Empty)
                return claimId;

            var header = _httpContextAccessor.HttpContext?.Request.Headers["X-Tenant-Id"].FirstOrDefault();
            return Guid.TryParse(header, out var headerId) ? headerId : Guid.Empty;
        }
    }

    public string? Name =>
        _principal?.FindFirstValue("name");

    public string? Email =>
        _principal?.FindFirstValue("email");

    /// <summary>
    /// Parses the <c>roles</c> claim (comma-separated strings emitted by
    /// Identity.AuthService at login)
    /// </summary>
    public IReadOnlyList<string> Roles
    {
        get
        {
            var raw = _principal?.FindFirstValue("roles");
            if (string.IsNullOrWhiteSpace(raw)) return [];
            return raw
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList()
                .AsReadOnly();
        }
    }

    /// <summary>
    /// Parses the <c>permissions</c> claim (comma-separated enum names emitted
    /// by Identity.AuthService at login) 
    /// </summary>
    public bool HasPermission(PermissionType permission)
    {
        if (_principal?.Identity?.IsAuthenticated is not true)
            return false;

        if (string.Equals(_principal.FindFirstValue(SuperAdminClaim), "true", StringComparison.OrdinalIgnoreCase))
            return true;

        var raw = _principal.FindFirstValue(PermissionsClaim);
        if (string.IsNullOrWhiteSpace(raw))
            return false;

        var required = permission.ToString();
        foreach (var token in raw.Split(','))
        {
            if (token.AsSpan().Trim().SequenceEqual(required))
                return true;
        }

        return false;
    }
}
