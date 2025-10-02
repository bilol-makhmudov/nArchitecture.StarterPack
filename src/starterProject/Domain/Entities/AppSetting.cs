namespace Domain.Entities;

public class AppSetting : ArchForge.Core.Security.Entities.AppSetting<int, int> 
{
    public int AccessTokenExpirationTime { get; set; }
    public byte AuthenticatorTypeEnum { get; set; }
    public string? EncryptedAppId { get; set; }

    public virtual UserLogin? ModifiedUser { get; set; } = default!;
    public virtual AppPermission AppPermission { get; set; } = default!;
}
