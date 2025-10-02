using ArchForge.Core.Persistence.Repositories;
using Domain.Entities;

namespace Application.Services.Repositories;
public interface IAppSettingRepository : IAsyncRepository<AppSetting, int>, IRepository<AppSetting, int> { }
