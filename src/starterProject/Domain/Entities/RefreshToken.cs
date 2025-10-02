using ArchForge.Core.Security.Entities;

namespace Domain.Entities;

public class RefreshToken : RefreshToken<long, long, int>
{
    public virtual UserLogin? ModifiedUser { get; set; } = default!;
    public virtual AppPermission AppPermission { get; set; } = default!;
    public virtual UserLogin UserLogin { get; set; } = default!;
}
