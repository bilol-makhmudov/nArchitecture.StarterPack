using Application.Services.Repositories.Dapper;
using ArchForge.Core.Persistence.Models.Dapper;
using ArchForge.Core.Persistence.Repositories;
using Dapper;
using Persistence.EntityConfigurations;
using System.Text;

namespace Persistence.Repositories.Dapper;
public class BranchDapperRepository : DapperBaseRepository<BranchDapperDto>, IBranchDapperRepository
{
    public async Task<IEnumerable<BranchDapperDto>> GetAllBranchesAsync(bool? isActive = null, bool isDeleted = false)
    {
        var param = new DynamicParameters();
        param.Add("@IsDeleted", isDeleted);

        var sqlBuilder = new StringBuilder();
        sqlBuilder.AppendLine("SELECT");
        sqlBuilder.AppendLine(" BranchId as Id,");
        sqlBuilder.AppendLine(" Name,");
        sqlBuilder.AppendLine(" Code,");
        sqlBuilder.AppendLine(" SortOrder,");
        sqlBuilder.AppendLine(" BranchEnum,");
        sqlBuilder.AppendLine(" IsActive");
        sqlBuilder.AppendLine($"FROM {BranchConfiguration.TableFullName}");
        sqlBuilder.AppendLine("WHERE IsDeleted = @IsDeleted");

        if (isActive.HasValue)
        {
            sqlBuilder.AppendLine("AND IsActive = @IsActive");
            param.Add("@IsActive", isActive.Value);
        }

        sqlBuilder.AppendLine("ORDER BY BranchId ASC");

        string sql = sqlBuilder.ToString();
        return await GetAllAsync(sql, param);
    }
}
