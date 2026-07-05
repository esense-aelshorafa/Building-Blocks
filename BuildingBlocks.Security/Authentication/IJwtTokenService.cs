using System.Security.Claims;

namespace eSense.PlatformX.BuildingBlocks.Security.Authentication;

public interface IJwtTokenService
{
    string GenerateToken(IEnumerable<Claim> claims);
    ClaimsPrincipal? ValidateToken(string token);
}
