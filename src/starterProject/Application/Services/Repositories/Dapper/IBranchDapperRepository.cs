using ArchForge.Core.Persistence.Models.Dapper;

namespace Application.Services.Repositories.Dapper;
public interface IBranchDapperRepository
{
    Task<IEnumerable<BranchDapperDto>> GetAllBranchesAsync(bool? isActive = null, bool isDeleted = false);
}
