using Application.Services.Repositories.Dapper;
using ArchForge.Core.Persistence.Models.Dapper;
using ArchForge.Core.Persistence.Repositories;
using ArchForge.Core.Security.Enums;
using Dapper;
using Persistence.EntityConfigurations;
using System.Text;

namespace Persistence.Repositories.Dapper;
public class UserLoginDapperRepository : DapperBaseRepository<UserLoginDapperDto>, IUserLoginDapperRepository
{
    private readonly ILoginGroupDapperRepository _loginGroupDapperRepository;
    private readonly IAppPermissionDapperRepository _appPermissionDapperRepository;
    private readonly IBranchDapperRepository _branchDapperRepository;

    public UserLoginDapperRepository(ILoginGroupDapperRepository loginGroupDapperRepository, IAppPermissionDapperRepository appPermissionDapperRepository, IBranchDapperRepository branchDapperRepository)
    {
        _loginGroupDapperRepository = loginGroupDapperRepository;
        _appPermissionDapperRepository = appPermissionDapperRepository;
        _branchDapperRepository = branchDapperRepository;
    }

    public async Task<UserLoginDapperDto?> GetByIdAsync(long id, bool withPermissions = false, bool withLoginGroups = false, bool withAuthorizedBranches = false, bool isDeleted = false, bool isActive = true, byte? branchId = null)
    {
        var param = new DynamicParameters();
        param.Add("@Id", id);
        param.Add("@IsDeleted", isDeleted);
        param.Add("@IsActive", isActive);

        var sqlBuilder = new StringBuilder();
        sqlBuilder.AppendLine("SELECT");
        sqlBuilder.AppendLine("  ul.UserLoginId AS Id,");
        sqlBuilder.AppendLine("  ul.StateId,");
        sqlBuilder.AppendLine("  s.Name AS StateName,");
        sqlBuilder.AppendLine("  ul.UserName,");
        sqlBuilder.AppendLine("  ul.Email,");
        sqlBuilder.AppendLine("  ul.GsmNumber,");
        sqlBuilder.AppendLine("  ul.FirstName,");
        sqlBuilder.AppendLine("  ul.LastName,");
        sqlBuilder.AppendLine("  ul.AccessFailedCount,");
        sqlBuilder.AppendLine("  ul.LockoutEndDate,");
        sqlBuilder.AppendLine("  ul.DiscountRate,");
        sqlBuilder.AppendLine("  ul.BranchId,");
        sqlBuilder.AppendLine("  ul.BranchAccess");
        sqlBuilder.AppendLine($"FROM {UserLoginConfiguration.TableFullName} ul");
        sqlBuilder.AppendLine($"INNER JOIN {UserLoginStateConfiguration.TableFullName} s ON ul.StateId = s.UserLoginStateId");
        sqlBuilder.AppendLine("WHERE ul.UserLoginId = @Id AND ul.IsDeleted = @IsDeleted AND ul.IsActive = @IsActive");

        if (branchId.HasValue)
        {
            sqlBuilder.AppendLine("  AND ul.BranchId = @BranchId");
            param.Add("@BranchId", branchId.Value);
        }

        sqlBuilder.AppendLine(";");

        string sql = sqlBuilder.ToString();
        var userLogin = await GetAsync(sql, param);
        if (userLogin is null) return null;

        if (withAuthorizedBranches)
        {
            var allBranches = await _branchDapperRepository.GetAllBranchesAsync(isActive: true);
            var userAccessEnum = (EnumBranch)Enum.ToObject(typeof(EnumBranch), userLogin.BranchAccess);

            var authorizedBranches = new List<BranchDapperDto>();
            foreach (var branchItem in allBranches.OrderByDescending(o => o.SortOrder))
            {
                var branchEnumValue = (byte)(branchItem.BranchEnum ?? 0);
                var branchEnum = (EnumBranch)Enum.ToObject(typeof(EnumBranch), branchEnumValue);

                if (userAccessEnum.HasFlag(branchEnum))
                    authorizedBranches.Add(branchItem);
            }

            userLogin.AuthorizedBranches = authorizedBranches.Select(b => b.Id).ToList();
        }

        if (withLoginGroups)
        {
            userLogin.LoginGroups = await _loginGroupDapperRepository.GetLoginGroupsByUserLoginIdAsync(userLogin.Id, isActive: true);
        }

        if (withPermissions)
        {
            var loginGroupsForPermissions = userLogin.LoginGroups ?? await _loginGroupDapperRepository.GetLoginGroupsByUserLoginIdAsync(userLogin.Id);
            userLogin.Permissions = loginGroupsForPermissions is not null && loginGroupsForPermissions.Any()
                ? await _appPermissionDapperRepository.GetListByLoginGroupsAsync(loginGroupIds: loginGroupsForPermissions.Select(lg => lg.Id), isActive: isActive)
                : Enumerable.Empty<AppPermissionDapperDto>();
        }

        return userLogin;
    }
}
