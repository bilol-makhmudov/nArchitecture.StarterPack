using ArchForge.Core.Persistence.Repositories;
using Domain.Entities;

namespace Application.Services.Repositories;

public interface IUserLoginGroupRepository : IAsyncRepository<UserLoginGroup, int>, IRepository<UserLoginGroup, int>
{
    Task<IList<LoginGroup>> GetLoginGroupsByUserLoginIdAsync(long userLoginId, int? applicationId = null);
}
