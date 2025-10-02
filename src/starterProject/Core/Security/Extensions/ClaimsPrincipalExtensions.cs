using System.Collections.Immutable;
using System.Security.Claims;

namespace ArchForge.Core.Security.Extensions;
public static class ClaimsPrincipalExtensions
{
    public static ICollection<string>? GetClaims(this ClaimsPrincipal claimsPrincipal, string claimType)
    {
        return claimsPrincipal?.FindAll(claimType)?.Select(x => x.Value).ToImmutableArray();
    }

    public static ICollection<string>? GetPermissionsClaim(this ClaimsPrincipal claimsPrincipal)
    {
        return claimsPrincipal?.GetClaims("permission");
    }

    public static ICollection<string>? GetLoginGroupsClaim(this ClaimsPrincipal claimsPrincipal)
    {
        return claimsPrincipal?.GetClaims("loginGroup");
    }

    public static string? GetIdClaim(this ClaimsPrincipal claimsPrincipal)
    {
        return claimsPrincipal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}
