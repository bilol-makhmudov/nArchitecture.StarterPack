using ArchForge.Core.Persistence.Repositories;
using ArchForge.Core.Security.Enums;

namespace ArchForge.Core.Security.Entities;
public class AppPermissionAuthenticatorType<TId, TAppPermissionId> : Entity<TId>
{
    public TAppPermissionId AppPermissionId { get; set; }
    public EnumAuthenticatorType AuthenticatorType { get; set; }

    public AppPermissionAuthenticatorType()
    {
        AppPermissionId = default!;
        AuthenticatorType = default!;
    }

    public AppPermissionAuthenticatorType(TAppPermissionId appPermissionId, EnumAuthenticatorType authenticatorType)
    {
        AppPermissionId = appPermissionId;
        AuthenticatorType = authenticatorType;
    }

    public AppPermissionAuthenticatorType(TId id, TAppPermissionId appPermissionId, EnumAuthenticatorType authenticatorType) : base(id)
    {
        AppPermissionId = appPermissionId;
        AuthenticatorType = authenticatorType;
    }
}
