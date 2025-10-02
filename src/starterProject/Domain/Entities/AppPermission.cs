namespace Domain.Entities;
public class AppPermission : ArchForge.Core.Security.Entities.AppPermission<int>
{
    public virtual UserLogin? ModifiedUser { get; set; } = default!;

    public virtual AppPermissionType AppPermissionType { get; set; } = default!;
    public virtual AppSetting AppSetting { get; set; } = default!;
    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = default!;

}
