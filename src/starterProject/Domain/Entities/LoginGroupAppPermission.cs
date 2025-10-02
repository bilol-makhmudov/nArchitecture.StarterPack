namespace Domain.Entities;
public class LoginGroupAppPermission : ArchForge.Core.Security.Entities.LoginGroupAppPermission<int, int, int>
{
    public virtual UserLogin? ModifiedUser { get; set; } = default!;
    public virtual LoginGroup LoginGroup { get; set; } = default!;
    public virtual AppPermission AppPermission { get; set; } = default!;
}
