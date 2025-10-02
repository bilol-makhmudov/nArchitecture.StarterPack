namespace Domain.Entities;

public class UserLoginGroup : ArchForge.Core.Security.Entities.UserLoginGroup<int, long, int>
{
    public virtual UserLogin? ModifiedUser { get; set; } = default!;
    public virtual UserLogin UserLogin { get; set; } = default!;
    public virtual LoginGroup LoginGroup { get; set; } = default!;
}
