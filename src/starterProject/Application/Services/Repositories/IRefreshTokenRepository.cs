using Domain.Entities;
using ArchForge.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IRefreshTokenRepository : IAsyncRepository<RefreshToken, long>, IRepository<RefreshToken, long>
{
    Task<List<RefreshToken>> GetOldRefreshTokensAsync(long userLoginId, int refreshTokenTtl, int applicationId);
}
