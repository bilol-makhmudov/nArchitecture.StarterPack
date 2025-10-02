using Application.Services.Repositories;
using ArchForge.Core.Persistence.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class RefreshTokenRepository : EfRepositoryBase<RefreshToken, long, BaseDbContext>, IRefreshTokenRepository
{
    public RefreshTokenRepository(BaseDbContext context) : base(context) { }

    public async Task<List<RefreshToken>> GetOldRefreshTokensAsync(long userLoginId, int refreshTokenTtl, int applicationId)
    {
        List<RefreshToken> tokens = await Query()
            .AsNoTracking()
            .Where(r =>
                r.UserLoginId == userLoginId
                && r.RevokedDate == null
                && r.ExpirationDate >= DateTime.UtcNow
                && r.ModifiedDate.AddSeconds(refreshTokenTtl) <= DateTime.UtcNow
                && r.ApplicationId == applicationId
            )
            .ToListAsync();

        return tokens;
    }
}
