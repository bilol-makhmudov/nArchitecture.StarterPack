using ArchForge.Core.Persistence.Repositories;
using Domain.Entities;

namespace Application.Services.Repositories;
public interface ILoginGroupAppPermissionRepository : IAsyncRepository<LoginGroupAppPermission, int>, IRepository<LoginGroupAppPermission, int> { }

