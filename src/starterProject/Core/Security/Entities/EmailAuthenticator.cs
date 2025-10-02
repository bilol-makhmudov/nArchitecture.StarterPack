using ArchForge.Core.Persistence.Repositories;

namespace ArchForge.Core.Security.Entities;
public class EmailAuthenticator<TUserLoginId> : Entity<TUserLoginId>
{
    public TUserLoginId UserLoginId { get; set; }
    public string? ActivationKey { get; set; }
    public bool IsVerified { get; set; }

    public EmailAuthenticator()
    {
        UserLoginId = default!;
    }

    public EmailAuthenticator(TUserLoginId userLoginId, bool isVerified)
    {
        UserLoginId = userLoginId;
        IsVerified = isVerified;
    }

    public EmailAuthenticator(TUserLoginId id, TUserLoginId userLoginId, bool isVerified) : base(id)
    {
        UserLoginId = userLoginId;
        IsVerified = isVerified;
    }
}
