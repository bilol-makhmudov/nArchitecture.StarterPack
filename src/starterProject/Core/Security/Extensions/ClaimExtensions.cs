using ArchForge.Core.Security.Enums;
using System.Security.Claims;

namespace ArchForge.Core.Security.Extensions;
public static class ClaimExtensions
{
    public static void AddEmail(this ICollection<Claim> claims, string? email)
    {
        if (!string.IsNullOrEmpty(email))
            claims.Add(new Claim(ClaimTypes.Email, email));
    }

    public static void AddUserName(this ICollection<Claim> claims, string? userName)
    {
        if (!string.IsNullOrEmpty(userName))
            claims.Add(new Claim(ClaimTypes.Name, userName));
    }

    public static void AddGivenName(this ICollection<Claim> claims, string name)
    {
        claims.Add(new Claim(ClaimTypes.GivenName, name));
    }

    public static void AddSurName(this ICollection<Claim> claims, string surName)
    {
        claims.Add(new Claim(ClaimTypes.Surname, surName));
    }

    public static void AddNameIdentifier(this ICollection<Claim> claims, string nameIdentifier)
    {
        claims.Add(new Claim(ClaimTypes.NameIdentifier, nameIdentifier));
    }

    public static void AddLoginGroups(this ICollection<Claim> claims, ICollection<string> loginGroups)
    {
        foreach (string loginGroup in loginGroups)
            claims.AddLoginGroup(loginGroup);
    }

    public static void AddLoginGroup(this ICollection<Claim> claims, string loginGroup)
    {
        claims.Add(new Claim("loginGroup", loginGroup));
    }

    public static void AddOrganizations(this ICollection<Claim> claims, ICollection<byte> organizations)
    {
        foreach (int organization in organizations)
            claims.AddOrganization(organization.ToString());
    }

    public static void AddOrganization(this ICollection<Claim> claims, string organization)
    {
        claims.Add(new Claim("authOrganization", organization));
    }

    public static void AddAuthApps(this ICollection<Claim> claims, ICollection<string> authApps)
    {
        foreach (string authApp in authApps)
            claims.AddAuthApp(authApp);
    }

    public static void AddAuthApp(this ICollection<Claim> claims, string authApp)
    {
        claims.Add(new Claim("authApp", authApp));
    }

    public static void AddState(this ICollection<Claim> claims, byte state)
    {
        claims.Add(new Claim("state", state.ToString()));
    }

    public static void AddBranches(this ICollection<Claim> claims, ICollection<string> branches)
    {
        foreach (string branch in branches)
            claims.AddBranch(branch);
    }

    public static void AddBranch(this ICollection<Claim> claims, string branch)
    {
        claims.Add(new Claim("branch", branch));
    }
}

