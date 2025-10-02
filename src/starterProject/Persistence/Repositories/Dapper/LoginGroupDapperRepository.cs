using Application.Services.Repositories.Dapper;
using ArchForge.Core.Persistence.Models.Dapper;
using ArchForge.Core.Persistence.Repositories;
using Dapper;
using Persistence.EntityConfigurations;

namespace Persistence.Repositories.Dapper;
public class LoginGroupDapperRepository : DapperBaseRepository<LoginGroupDapperDto>, ILoginGroupDapperRepository
{
    public async Task<LoginGroupDapperDto?> GetByIdAsync(int id, bool? isActive = null, bool isDeleted = false)
    {
        var param = new DynamicParameters();
        param.Add("@Id", id);
        param.Add("@IsDeleted", isDeleted);

        var sql = $@"SELECT
                    LoginGroupId as Id,
                    Name,
                    Description,
                    LogOutTimeParameter, 
                    IsActive
                  FROM {LoginGroupConfiguration.TableFullName}
                  WHERE LoginGroupId = @Id AND IsDeleted = @IsDeleted AND LoginGroupId != 1";

        if (isActive.HasValue)
        {
            sql += " AND IsActive = @IsActive";
            param.Add("@IsActive", isActive.Value);
        }

        return await GetAsync(sql, param);
    }

    public async Task<IEnumerable<LoginGroupDapperDto>> GetListAsync(bool? isActive = null, bool isDeleted = false)
    {
        var param = new DynamicParameters();
        param.Add("@IsDeleted", isDeleted);

        var sql = $@"SELECT
                    LoginGroupId as Id,
                    Name,
                    Description,
                    LogOutTimeParameter, 
                    IsActive
                  FROM {LoginGroupConfiguration.TableFullName}
                  WHERE IsDeleted = @IsDeleted AND LoginGroupId != 1";

        if (isActive.HasValue)
        {
            sql += " AND IsActive = @IsActive";
            param.Add("@IsActive", isActive.Value);
        }

        sql += " ORDER BY Name ASC";

        return await GetAllAsync(sql, param);
    }

    public async Task<IEnumerable<LoginGroupDapperDto>> GetLoginGroupsByUserLoginIdAsync(long userLoginId, bool? isActive = null, bool isDeleted = false)
    {
        var param = new DynamicParameters();
        param.Add("@UserLoginId", userLoginId);
        param.Add("@IsDeleted", isDeleted);
        var sql = $@"SELECT
                      LG.LoginGroupId AS Id,
                      LG.Name,
                      LG.Description,
                      LG.LogOutTimeParameter,
                      LG.LogOutTimeParameter,
                      LG.IsActive
                      FROM
                          {LoginGroupConfiguration.TableFullName} LG
                      JOIN
                          {UserLoginGroupConfiguration.TableFullName} ULG ON LG.LoginGroupId = ULG.LoginGroupId
                      WHERE
                          ULG.UserLoginId = @UserLoginId AND LG.IsDeleted = @IsDeleted AND ULG.IsDeleted = 0";

        if (isActive.HasValue)
        {
            sql += " AND LG.IsActive = @IsActive";
            param.Add("@IsActive", isActive.Value);
        }
        return await GetAllAsync(sql, param);
    }

    public async Task<bool> IsUsedAsync(int id, CancellationToken cancellationToken = default)
    {
        var sql = $@"
                    IF EXISTS (SELECT 1 FROM {UserLoginGroupConfiguration.TableFullName} WHERE LoginGroupId = @Id AND IsDeleted = 0)
                        SELECT CAST(1 AS BIT)
                    ELSE
                        SELECT CAST(0 AS BIT)";
        var param = new DynamicParameters();
        param.Add("@Id", id);

        return await ExecuteScalarAsync(sql, param);
    }
}
