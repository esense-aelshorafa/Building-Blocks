using eSense.PlatformX.BuildingBlocks.Common.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace eSense.PlatformX.BuildingBlocks.Security.Authorization;

/// <summary>
/// Action / class attribute that gates an endpoint behind a specific
/// <see cref="PermissionType"/>. Reads permissions from the authenticated
/// principal's <c>permissions</c> claim (comma-separated enum names, as emitted by
/// Identity.AuthService at login). Users with the <c>is_super_admin</c> claim bypass
/// every check.
///
/// Behavior:
///   - Unauthenticated principal           → 401 Unauthorized
///   - Authenticated but missing permission → 403 Forbidden (with code + message body)
///   - Permission present OR super admin    → pass through to the action
///
/// Stack with multiple attributes to require ALL listed permissions (AND semantics).
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class HasPermissionAttribute : Attribute, IAuthorizationFilter
{
    private const string PermissionsClaim = "permissions";
    private const string SuperAdminClaim = "is_super_admin";

    public PermissionType[] Permissions { get; }

    public HasPermissionAttribute(PermissionType permission)
    {
        Permissions = new[] { permission };
    }

    public HasPermissionAttribute(PermissionType[] permissions)
    {
        Permissions = permissions;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        if (user?.Identity?.IsAuthenticated is not true)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        // Super admin bypass — matches the bypass shape used by Identity.AuthService.
        if (string.Equals(user.FindFirst(SuperAdminClaim)?.Value, "true", StringComparison.OrdinalIgnoreCase))
            return;

        var raw = user.FindFirst(PermissionsClaim)?.Value;
        if (!string.IsNullOrWhiteSpace(raw))
        {
            // Comma-separated enum names. Use a span split to avoid an allocation per request.
            foreach (var permission in Permissions)
            {
                var required = permission.ToString();
                foreach (var segment in raw.AsSpan().EnumerateLines())
                {
                    // Some tokens may be ',\n'-terminated; split on comma within the line.
                    foreach (var range in segment.Split(','))
                    {
                        if (segment[range].Trim().SequenceEqual(required))
                            return;
                    }
                }
            }
        }

        context.Result = new ObjectResult(new
        {
            Code = "Auth.Forbidden",
            Message = $"Missing required permission: {string.Join(", ", Permissions)}.",
        })
        {
            StatusCode = StatusCodes.Status403Forbidden,
        };
    }
}
