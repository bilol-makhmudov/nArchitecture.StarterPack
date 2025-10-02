using Application.Services.Repositories;
using ArchForge.Core.Persistence.Repositories;
using Domain.Entities;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class UserLoginRepository : EfRepositoryBase<UserLogin, long, BaseDbContext>, IUserLoginRepository
{
    public UserLoginRepository(BaseDbContext context) : base(context) { }
}
