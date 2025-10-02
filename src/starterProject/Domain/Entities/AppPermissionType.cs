namespace Domain.Entities;
public class AppPermissionType : ArchForge.Core.Security.Entities.AppPermissionType<byte>
{
    public virtual UserLogin? ModifiedUser { get; set; } = default!;

}
