using Application.Services.Repositories;
using ArchForge.Core.Persistence.Repositories;
using Domain.Entities;
using Persistence.Contexts;

namespace Persistence.Repositories;
public class LoginGroupAppPermissionRepository : EfRepositoryBase<LoginGroupAppPermission, int, BaseDbContext>, ILoginGroupAppPermissionRepository
{
    public LoginGroupAppPermissionRepository(BaseDbContext context) : base(context) { }
}
