using Application.Services.Repositories;
using AutoMapper;
using ArchForge.Core.Application.Helpers;
using ArchForge.Core.Security.Entities;
using ArchForge.Core.Security.Enums;
using ArchForge.Core.Security.JWT;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Collections.Immutable;

namespace Application.Services.AuthService;

public class AuthManager : IAuthService
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ITokenHelper<long, int, byte, int, long> _tokenHelper;
    private readonly TokenOptions _tokenOptions;
    private readonly IUserLoginGroupRepository _userLoginGroupRepository;
    private readonly ILoginGroupAppPermissionRepository _loginGroupAppPermissionRepository;
    private readonly IAppSettingRepository _appSettingRepository;
    private readonly IBranchRepository _branchRepository;
    private readonly IMapper _mapper;

    public AuthManager(
        IUserLoginGroupRepository userLoginGroupRepository,
        IRefreshTokenRepository refreshTokenRepository,
        ITokenHelper<long, int, byte, int, long> tokenHelper,
        ILoginGroupAppPermissionRepository loginGroupAppPermissionRepository,
        IConfiguration configuration,
        IBranchRepository branchRepository,
        IMapper mapper,
        IAppSettingRepository appSettingRepository)
    {
        _userLoginGroupRepository = userLoginGroupRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _appSettingRepository = appSettingRepository;
        _loginGroupAppPermissionRepository = loginGroupAppPermissionRepository;
        _branchRepository = branchRepository;
        _tokenHelper = tokenHelper;

        const string tokenOptionsConfigurationSection = "TokenOptions";
        _tokenOptions =
            configuration.GetSection(tokenOptionsConfigurationSection).Get<TokenOptions>()
            ?? throw new NullReferenceException($"\"{tokenOptionsConfigurationSection}\" section cannot found in configuration");
        _mapper = mapper;
    }

    public async Task<AccessToken> CreateAccessToken(UserLogin userLogin, AppSetting? appSetting = null)
    {
        var userLoginGroupIds = userLogin.UserLoginGroups.Select(x => x.LoginGroupId).ToList();
        var predicate = PredicateBuilder.True<LoginGroupAppPermission>();
        predicate = predicate.And(p => p.AppPermission.AppPermissionTypeId == (byte)EnumAppPermissionType.Application);
        if (userLoginGroupIds.Any())
            predicate = predicate.And(p => userLoginGroupIds.Contains(p.LoginGroupId));

        var allBranches = await _branchRepository.GetAllListAsync(enableTracking: false);
        var userAccessEnum = (EnumBranch)Enum.ToObject(typeof(EnumBranch), userLogin.BranchAccess);
        var authorizedBranches = new List<Branch<byte>>();
        foreach (var branchItem in allBranches.OrderByDescending(o => o.SortOrder))
        {
            var branchEnum = (EnumBranch)Enum.ToObject(typeof(EnumBranch), branchItem.BranchEnum);
            if (userAccessEnum.HasFlag(branchEnum))
                authorizedBranches.Add(branchItem);
        }

        var loginGroupAppPermissions = await _loginGroupAppPermissionRepository.GetAllListAsync(predicate: predicate, include: p => p.Include(x => x.AppPermission));
        AccessToken accessToken = _tokenHelper.CreateToken(
            userLogin,
            loginGroupAppPermissions.Select(lg => (LoginGroup<int>)lg.LoginGroup).ToImmutableList(),
            authorizedBranches.ToImmutableList(),
            appSetting != null ? appSetting.AccessTokenExpirationTime : 300
        );
        return accessToken;
    }

    public async Task<RefreshToken> AddRefreshToken(RefreshToken refreshToken)
    {
        RefreshToken addedRefreshToken = await _refreshTokenRepository.AddAsync(refreshToken);
        return addedRefreshToken;
    }

    public async Task DeleteOldRefreshTokens(long userId, int applicationId)
    {
        IList<LoginGroup> loginGroups = await _userLoginGroupRepository.GetLoginGroupsByUserLoginIdAsync(userId, applicationId);
        int fallbackTtlSeconds = _tokenOptions.RefreshTokenTTL;

        int refreshTokenTTL = loginGroups
            .Where(c => c.LogOutTimeParameter.HasValue && c.LogOutTimeParameter.Value > 0)
            .Select(c => c.LogOutTimeParameter!.Value)
            .DefaultIfEmpty(fallbackTtlSeconds)
            .Max();
        List<RefreshToken> refreshTokens = await _refreshTokenRepository.GetOldRefreshTokensAsync(
            userId,
            refreshTokenTTL,
            applicationId
        );
        await _refreshTokenRepository.DeleteRangeAsync(refreshTokens);
    }

    public async Task<RefreshToken?> GetRefreshTokenByToken(string token)
    {
        RefreshToken? refreshToken = await _refreshTokenRepository.GetAsync(predicate: r => r.Token == token);
        return refreshToken;
    }

    public async Task RevokeRefreshToken(
        RefreshToken refreshToken,
        string ipAddress,
        string? reason = null,
        string? replacedByToken = null
    )
    {
        refreshToken.RevokedDate = DateTime.UtcNow;
        refreshToken.RevokedByIp = ipAddress;
        refreshToken.ReasonRevoked = reason;
        refreshToken.ReplacedByToken = replacedByToken;
        await _refreshTokenRepository.UpdateAsync(refreshToken);
    }

    public async Task<RefreshToken> RotateRefreshToken(UserLogin user, RefreshToken refreshToken, string ipAddress)
    {
        IList<LoginGroup> loginGroups = await _userLoginGroupRepository.GetLoginGroupsByUserLoginIdAsync(user.Id, refreshToken.ApplicationId);

        IList<ArchForge.Core.Security.Entities.LoginGroup<int>> coreLoginGroups = loginGroups
        .Cast<ArchForge.Core.Security.Entities.LoginGroup<int>>()
        .ToList();

        ArchForge.Core.Security.Entities.RefreshToken<long, long, int> newCoreRefreshToken = _tokenHelper.CreateRefreshToken(
            user,
            coreLoginGroups,
            ipAddress,
            refreshToken.ApplicationId
        );

        RefreshToken newRefreshToken = _mapper.Map<RefreshToken>(newCoreRefreshToken);
        await RevokeRefreshToken(refreshToken, ipAddress, reason: "Replaced by new token", newRefreshToken.Token);
        return newRefreshToken;
    }

    public async Task RevokeDescendantRefreshTokens(RefreshToken refreshToken, string ipAddress, string reason)
    {
        RefreshToken? childToken = await _refreshTokenRepository.GetAsync(predicate: r =>
            r.Token == refreshToken.ReplacedByToken
        );

        if (childToken is not null)
        {
            if (childToken?.RevokedDate != null && childToken.ExpirationDate <= DateTime.UtcNow)
                await RevokeRefreshToken(childToken, ipAddress, reason);
            else
                await RevokeDescendantRefreshTokens(refreshToken: childToken!, ipAddress, reason);
        }

    }

    public async Task<RefreshToken> CreateRefreshToken(UserLogin user, string ipAddress, int applicationId)
    {
        IList<LoginGroup> loginGroups = await _userLoginGroupRepository.GetLoginGroupsByUserLoginIdAsync(user.Id, applicationId);

        IList<ArchForge.Core.Security.Entities.LoginGroup<int>> coreLoginGroups = loginGroups
        .Cast<ArchForge.Core.Security.Entities.LoginGroup<int>>()
        .ToList();

        ArchForge.Core.Security.Entities.RefreshToken<long, long, int> coreRefreshToken = _tokenHelper.CreateRefreshToken(
            user,
            coreLoginGroups,
            ipAddress,
            applicationId
        );
        RefreshToken refreshToken = _mapper.Map<RefreshToken>(coreRefreshToken);
        return refreshToken;
    }

    public async Task RevokeRefreshTokensByUserLoginIds(List<long> userLoginIds, string? ipAddress, string? reason = null, string? replacedByToken = null)
    {
        if (!userLoginIds.Any())
            return;

        var refreshTokens = await _refreshTokenRepository.Query().Where(rt => userLoginIds.Contains(rt.UserLoginId) && rt.RevokedDate == null).ToListAsync();

        foreach (var token in refreshTokens)
        {
            token.RevokedDate = DateTime.UtcNow;
            token.RevokedByIp = ipAddress;
            token.ReasonRevoked = reason ?? "Login group was updated";

            await _refreshTokenRepository.UpdateAsync(token);
        }
    }
}
