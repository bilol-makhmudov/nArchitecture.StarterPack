using ArchForge.Core.Persistence.Models.Dapper;

namespace Application.Services.Repositories.Dapper;
public interface ILoginGroupDapperRepository
{
    Task<LoginGroupDapperDto?> GetByIdAsync(int id, bool? isActive = null, bool isDeleted = false);
    Task<IEnumerable<LoginGroupDapperDto>> GetListAsync(bool? isActive = null, bool isDeleted = false);
    Task<IEnumerable<LoginGroupDapperDto>> GetLoginGroupsByUserLoginIdAsync(long userLoginId, bool? isActive = null, bool isDeleted = false);
    Task<bool> IsUsedAsync(int id, CancellationToken cancellationToken = default);
}
