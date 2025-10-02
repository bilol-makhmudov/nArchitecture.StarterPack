using ArchForge.Core.Security.Entities;

namespace ArchForge.Core.Security.JWT;
public interface ITokenHelper<TUserLoginId, TLoginGroupId, TBranchId, TAppPermissionId, TRefreshTokenId>
{
    public AccessToken CreateToken(UserLogin<TUserLoginId> userLogin, IList<LoginGroup<TLoginGroupId>> loginGroups, IList<Branch<TBranchId>> branchIds, int accessTokenExpirationTime);

    public RefreshToken<TRefreshTokenId, TUserLoginId, TAppPermissionId> CreateRefreshToken(
        UserLogin<TUserLoginId> userLogin,
        IList<LoginGroup<TLoginGroupId>> loginGroups,
        string ipAddress,
        TAppPermissionId applicationId
        );
}

