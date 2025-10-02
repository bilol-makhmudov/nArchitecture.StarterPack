using ArchForge.Core.Security.Entities;

namespace Domain.Entities;

public class UserLogin : UserLogin<long>
{
    public virtual Branch? Branch { get; set; } = default!;
    public virtual UserLogin? ModifiedUser { get; set; } = default!;
    public virtual AuthProvider AuthProvider { get; set; } = default!;
    public virtual UserLoginState UserLoginState { get; set; } = default!;
    public virtual ICollection<UserLoginGroup> UserLoginGroups { get; set; } = default!;
    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = default!;
    public virtual ICollection<OtpAuthenticator> OtpAuthenticators { get; set; } = default!;
    public virtual ICollection<EmailAuthenticator> EmailAuthenticators { get; set; } = default!;
}
