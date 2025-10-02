using ArchForge.Core.Persistence.Repositories;

namespace ArchForge.Core.Security.Entities;
public class AppSetting<TId, TAppPermissionId> : Entity<TId>
{
    public TAppPermissionId ApplicationId { get; set; }
    public string ApplicationName { get; set; }
    public string RedirectUrl { get; set; }

    public AppSetting()
    {
        ApplicationId = default!;
        ApplicationName = string.Empty;
        RedirectUrl = string.Empty;
    }

    public AppSetting(TAppPermissionId applicationId, string applicationName, string redirectUrl)
    {
        ApplicationId = applicationId;
        ApplicationName = applicationName;
        RedirectUrl = redirectUrl;
    }

    public AppSetting(TId id, TAppPermissionId applicationId, string applicationName, string redirectUrl) : base(id)
    {
        ApplicationId = applicationId;
        ApplicationName = applicationName;
        RedirectUrl = redirectUrl;
    }
}
