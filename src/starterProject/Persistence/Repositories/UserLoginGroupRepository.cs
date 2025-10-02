using Application.Services.Repositories;
using ArchForge.Core.Application.Helpers;
using ArchForge.Core.Persistence.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class UserLoginGroupRepository : EfRepositoryBase<UserLoginGroup, int, BaseDbContext>, IUserLoginGroupRepository
{
    public UserLoginGroupRepository(BaseDbContext context) : base(context) { }

    public async Task<IList<LoginGroup>> GetLoginGroupsByUserLoginIdAsync(long meritID, int? applicationId = null)
    {
        var predicate = PredicateBuilder.True<UserLoginGroup>();
        predicate = predicate.And(p => p.UserLoginId.Equals(meritID));
        if (applicationId.HasValue)
            predicate = predicate.And(p => p.LoginGroup.LoginGroupAppPermissions.Any(a => a.AppPermissionId == applicationId.Value));
        List<LoginGroup> loginGroups = await Query()
            .AsNoTracking()
            .Where(predicate)
            .Select(p => new LoginGroup { Id = p.LoginGroupId, Name = p.LoginGroup.Name, LogOutTimeParameter = p.LoginGroup.LogOutTimeParameter })
            .ToListAsync();

        return loginGroups;
    }
}
