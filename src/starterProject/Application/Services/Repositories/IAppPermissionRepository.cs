using ArchForge.Core.Persistence.Repositories;
using Domain.Entities;

namespace Application.Services.Repositories;
public interface IAppPermissionRepository : IAsyncRepository<AppPermission, int>, IRepository<AppPermission, int> { }
