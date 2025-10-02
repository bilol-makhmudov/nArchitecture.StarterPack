using ArchForge.Core.Persistence.Repositories;

namespace ArchForge.Core.Security.Entities;
public class LoginGroupAppPermission<TId, TAppPermissionId, TLoginGroupId> : Entity<TId>
{
    public TAppPermissionId AppPermissionId { get; set; }
    public TLoginGroupId LoginGroupId { get; set; }

    public LoginGroupAppPermission()
    {
        AppPermissionId = default!;
        LoginGroupId = default!;
    }

    public LoginGroupAppPermission(TAppPermissionId appPermissionId, TLoginGroupId loginGroupId)
    {
        AppPermissionId = appPermissionId;
        LoginGroupId = loginGroupId;
    }

    public LoginGroupAppPermission(TId id, TAppPermissionId appPermissionId, TLoginGroupId loginGroupId) : base(id)
    {
        AppPermissionId = appPermissionId;
        LoginGroupId = loginGroupId;
    }
}
