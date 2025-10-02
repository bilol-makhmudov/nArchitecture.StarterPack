using ArchForge.Core.Security.Encryption;
using ArchForge.Core.Security.Entities;
using ArchForge.Core.Security.Extensions;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Immutable;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

namespace ArchForge.Core.Security.JWT;
public class JwtHelper<TUserLoginId, TLoginGroupId, TBranchId, TAppPermissionId, TRefreshTokenId> : ITokenHelper<TUserLoginId, TLoginGroupId, TBranchId, TAppPermissionId, TRefreshTokenId>
{
    private readonly TokenOptions _tokenOptions;
    public JwtHelper(TokenOptions tokenOptions)
    {
        _tokenOptions = tokenOptions;
    }

    public virtual AccessToken CreateToken(UserLogin<TUserLoginId> user, IList<LoginGroup<TLoginGroupId>> loginGroups, IList<Branch<TBranchId>> branchIds, int accessTokenExpirationTime)
    {
        DateTime accessTokenExpiration = DateTime.UtcNow.AddSeconds(accessTokenExpirationTime);
        SecurityKey securityKey = SecurityKeyHelper.CreateSecurityKey(_tokenOptions.SecurityKey);
        SigningCredentials signingCredentials = SigningCredentialsHelper.CreateSigningCredentials(securityKey);
        JwtSecurityToken jwt = CreateJwtSecurityToken(
            _tokenOptions,
            user,
            signingCredentials,
            loginGroups,
            branchIds,
            accessTokenExpiration
        );
        JwtSecurityTokenHandler jwtSecurityTokenHandler = new();
        string? token = jwtSecurityTokenHandler.WriteToken(jwt);

        return new AccessToken() { Token = token, ExpirationDate = accessTokenExpiration };
    }

    public RefreshToken<TRefreshTokenId, TUserLoginId, TAppPermissionId> CreateRefreshToken(
        UserLogin<TUserLoginId> user,
        IList<LoginGroup<TLoginGroupId>> loginGroups,
        string ipAddress,
         TAppPermissionId applicationId)
    {
        int fallbackTtlSeconds = _tokenOptions.RefreshTokenTTL;

        int refreshTokenTTL = loginGroups
            .Where(c => c.LogOutTimeParameter.HasValue && c.LogOutTimeParameter.Value > 0)
            .Select(c => c.LogOutTimeParameter!.Value)
            .DefaultIfEmpty(fallbackTtlSeconds)
            .Max();

        return new RefreshToken<TRefreshTokenId, TUserLoginId, TAppPermissionId>()
        {
            UserLoginId = user.Id,
            Token = randomRefreshToken(),
            ExpirationDate = DateTime.UtcNow.AddSeconds(refreshTokenTTL),
            CreatedByIp = ipAddress,
            ApplicationId = applicationId
        };
    }

    public virtual JwtSecurityToken CreateJwtSecurityToken(
        TokenOptions tokenOptions,
        UserLogin<TUserLoginId> userLogin,
        SigningCredentials signingCredentials,
        IList<LoginGroup<TLoginGroupId>> loginGroups,
        IList<Branch<TBranchId>> branchIds,
        DateTime accessTokenExpiration
    )
    {
        return new JwtSecurityToken(
            tokenOptions.Issuer,
            tokenOptions.Audience,
            expires: accessTokenExpiration,
            notBefore: DateTime.UtcNow,
            claims: SetClaims(userLogin, loginGroups, branchIds),
            signingCredentials: signingCredentials
        );
    }

    protected virtual IEnumerable<Claim> SetClaims(UserLogin<TUserLoginId> user, IList<LoginGroup<TLoginGroupId>> loginGroups, IList<Branch<TBranchId>> branchIds)
    {
        List<Claim> claims = [];
        claims.AddNameIdentifier(user.Id!.ToString()!);
        claims.AddEmail(user.Email);
        claims.AddUserName(user.UserName);
        claims.AddGivenName(user.FirstName);
        claims.AddSurName(user.LastName);
        claims.AddState(user.StateId!);
        claims.AddBranches(branchIds.Select(b => b!.ToString()!).ToList());

        return claims.ToImmutableList();
    }

    private string randomRefreshToken()
    {
        byte[] numberByte = new byte[32];
        using var random = RandomNumberGenerator.Create();
        random.GetBytes(numberByte);
        return Convert.ToBase64String(numberByte);
    }
}
