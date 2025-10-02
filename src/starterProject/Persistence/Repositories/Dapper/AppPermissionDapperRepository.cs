using Application.Services.Repositories.Dapper;
using ArchForge.Core.Persistence.Models.Dapper;
using ArchForge.Core.Persistence.Repositories;
using Dapper;
using Persistence.EntityConfigurations;
using System.Text;

namespace Persistence.Repositories.Dapper;
public class AppPermissionDapperRepository : DapperBaseRepository<AppPermissionDapperDto>, IAppPermissionDapperRepository
{
    public async Task<IEnumerable<AppPermissionDapperDto>> GetListAsync(int applicationId = 1, bool isActive = true, bool isDeleted = false)
    {
        var param = new DynamicParameters();
        param.Add("@IsDeleted", isDeleted);
        param.Add("@IsActive", isActive);

        var sqlBuilder = new StringBuilder();
        sqlBuilder.AppendLine("SELECT");
        sqlBuilder.AppendLine(" ap.AppPermissionId as Id,");
        sqlBuilder.AppendLine(" ap.AppPermissionTypeId, apt.Name as AppPermissionTypeName,");
        sqlBuilder.AppendLine(" ap.Name,");
        sqlBuilder.AppendLine(" ap.GroupName");
        sqlBuilder.AppendLine($"FROM {AppPermissionConfiguration.TableFullName} ap");
        sqlBuilder.AppendLine($"JOIN {AppPermissionTypeConfiguration.TableFullName} apt ON ap.AppPermissionTypeId = apt.AppPermissionTypeId");
        sqlBuilder.AppendLine("WHERE ap.IsDeleted = @IsDeleted AND ap.IsActive = @IsActive AND ap.Hierarchy.IsDescendantOf(0x) = 1");
        sqlBuilder.AppendLine("ORDER BY Id");

        string sql = sqlBuilder.ToString();
        return await GetAllAsync(sql, param);
    }

    public async Task<IEnumerable<AppPermissionDapperDto>> GetListByLoginGroupsAsync(IEnumerable<int> loginGroupIds, bool isActive = true, bool isDeleted = false)
    {
        var sqlBuilder = new StringBuilder();
        sqlBuilder.AppendLine("SELECT DISTINCT");
        sqlBuilder.AppendLine(" ap.AppPermissionId AS Id,");
        sqlBuilder.AppendLine(" ap.AppPermissionTypeId,");
        sqlBuilder.AppendLine(" apt.Name AS AppPermissionTypeName,");
        sqlBuilder.AppendLine(" ap.Name,");
        sqlBuilder.AppendLine(" ap.GroupName");
        sqlBuilder.AppendLine($"FROM {AppPermissionConfiguration.TableFullName} ap");
        sqlBuilder.AppendLine($"JOIN {AppPermissionTypeConfiguration.TableFullName} apt ON ap.AppPermissionTypeId = apt.AppPermissionTypeId");
        sqlBuilder.AppendLine($"JOIN {LoginGroupAppPermissionConfiguration.TableFullName} lga ON ap.AppPermissionId = lga.AppPermissionId");
        sqlBuilder.AppendLine("WHERE ap.IsDeleted = @isDeleted AND ap.IsActive = @isActive");
        sqlBuilder.AppendLine("  AND lga.IsDeleted = @isDeleted AND lga.IsActive = @isActive");
        sqlBuilder.AppendLine("  AND ap.Hierarchy.IsDescendantOf(0x) = 1");
        sqlBuilder.AppendLine("  AND lga.LoginGroupId IN @loginGroupIds");
        sqlBuilder.AppendLine("ORDER BY ap.AppPermissionId;");

        string sql = sqlBuilder.ToString();
        var result = await GetAllAsync(sql, new { loginGroupIds, isDeleted, isActive });
        return result;
    }

    public async Task<IEnumerable<int>> GetIdsByLoginGroupId(int loginGroupId, bool isActive = true, bool isDeleted = false)
    {
        var param = new DynamicParameters();
        param.Add("@LoginGroupId", loginGroupId);
        param.Add("@IsDeleted", isDeleted);
        param.Add("@IsActive", isActive);

        var sqlBuilder = new StringBuilder();
        sqlBuilder.AppendLine("SELECT ap.AppPermissionId as Id");
        sqlBuilder.AppendLine("FROM Security.AppPermissions ap");
        sqlBuilder.AppendLine($"INNER JOIN {LoginGroupAppPermissionConfiguration.TableFullName} lga ON ap.AppPermissionId = lga.AppPermissionId");
        sqlBuilder.AppendLine("WHERE lga.LoginGroupId = @LoginGroupId");
        sqlBuilder.AppendLine(" AND ap.IsDeleted = @IsDeleted");
        sqlBuilder.AppendLine(" AND ap.IsActive = @IsActive");
        sqlBuilder.AppendLine(" AND lga.IsDeleted = @IsDeleted");
        sqlBuilder.AppendLine(" AND lga.IsActive = @IsActive");

        string sql = sqlBuilder.ToString();
        var result = await GetAllAsync(sql, param);
        IEnumerable<int> ids = result.Select(x => x.Id);
        return ids;
    }

    public async Task<IEnumerable<AppPermissionDapperDto>> GetAllAppPermissionsAsync(bool? isActive = null, bool isSelectable = true, bool isDeleted = false)
    {
        var param = new DynamicParameters();
        param.Add("@IsDeleted", isDeleted);
        param.Add("@isSelectable", isSelectable);

        var sqlBuilder = new StringBuilder();
        sqlBuilder.AppendLine("SELECT");
        sqlBuilder.AppendLine(" AppPermissionId AS Id,");
        sqlBuilder.AppendLine(" Name,");
        sqlBuilder.AppendLine(" GroupName,");
        sqlBuilder.AppendLine(" Description");
        sqlBuilder.AppendLine($"FROM {AppPermissionConfiguration.TableFullName}");
        sqlBuilder.AppendLine("WHERE IsDeleted = @IsDeleted and IsSelectable = @isSelectable and ParentAppPermissionId is not null");

        if (isActive.HasValue)
        {
            sqlBuilder.AppendLine("AND IsActive = @IsActive");
            param.Add("@IsActive", isActive.Value);
        }

        sqlBuilder.AppendLine("ORDER BY AppPermissionId ASC");

        string sql = sqlBuilder.ToString();
        return await GetAllAsync(sql, param);
    }
}
