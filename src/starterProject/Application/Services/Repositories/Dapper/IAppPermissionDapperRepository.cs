using ArchForge.Core.Persistence.Models.Dapper;

namespace Application.Services.Repositories.Dapper;
public interface IAppPermissionDapperRepository
{
    Task<IEnumerable<AppPermissionDapperDto>> GetListAsync(int applicationId = 1, bool isActive = true, bool isDeleted = false);
    Task<IEnumerable<AppPermissionDapperDto>> GetListByLoginGroupsAsync(IEnumerable<int> loginGroupIds, bool isActive = true, bool isDeleted = false);

    Task<IEnumerable<int>> GetIdsByLoginGroupId(int loginGroupId, bool isActive = true, bool isDeleted = false);

    Task<IEnumerable<AppPermissionDapperDto>> GetAllAppPermissionsAsync(bool? isActive = null, bool isSelectable = true, bool isDeleted = false);

}
