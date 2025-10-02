namespace Domain.Entities;
public class LoginGroup : ArchForge.Core.Security.Entities.LoginGroup<int>
{
    public virtual UserLogin? ModifiedUser { get; set; } = default!;
    public virtual ICollection<LoginGroupAppPermission> LoginGroupAppPermissions { get; set; } = default!;
    public virtual ICollection<UserLoginGroup> UserLoginGroups { get; set; } = default!;
}

