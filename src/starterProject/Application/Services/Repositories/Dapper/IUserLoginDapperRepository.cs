using ArchForge.Core.Persistence.Models.Dapper;

namespace Application.Services.Repositories.Dapper;
public interface IUserLoginDapperRepository
{
    Task<UserLoginDapperDto?> GetByIdAsync(long id, bool withPermissions = false, bool withLoginGroups = false, bool withAuthorizedBranches = false, bool isDeleted = false, bool isActive = true, byte? branchId = null);
}
