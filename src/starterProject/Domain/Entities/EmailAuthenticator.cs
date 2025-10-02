using ArchForge.Core.Security.Entities;

namespace Domain.Entities;

public class EmailAuthenticator : EmailAuthenticator<long>
{
    public virtual UserLogin? ModifiedUser { get; set; } = default!;
    public virtual UserLogin UserLogin { get; set; } = default!;
}
