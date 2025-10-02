using Domain.Entities;
using ArchForge.Core.Security.JWT;

namespace Application.Services.AuthService;

public interface IAuthService
{
    public Task<AccessToken> CreateAccessToken(UserLogin user, AppSetting? appSetting = null);
    public Task<RefreshToken> CreateRefreshToken(UserLogin user, string ipAddress, int applicationId);
    public Task<RefreshToken?> GetRefreshTokenByToken(string refreshToken);
    public Task<RefreshToken> AddRefreshToken(RefreshToken refreshToken);
    public Task DeleteOldRefreshTokens(long userId, int applicationId);
    public Task RevokeDescendantRefreshTokens(RefreshToken refreshToken, string ipAddress, string reason);
    public Task RevokeRefreshToken(RefreshToken token, string ipAddress, string? reason = null, string? replacedByToken = null);
    public Task RevokeRefreshTokensByUserLoginIds(List<long> userLoginIds, string? ipAddress, string? reason = null, string? replacedByToken = null);
    public Task<RefreshToken> RotateRefreshToken(UserLogin user, RefreshToken refreshToken, string ipAddress);
}
