using Application.Services.Repositories;
using ArchForge.Core.Persistence.Repositories;
using Domain.Entities;
using Persistence.Contexts;

namespace Persistence.Repositories;
public class AppSettingRepository : EfRepositoryBase<AppSetting, int, BaseDbContext>, IAppSettingRepository
{
    public AppSettingRepository(BaseDbContext context) : base(context) { }
}
