using ArchForge.Core.Persistence.Repositories;

namespace ArchForge.Core.Security.Entities;
public class OtpAuthenticator<TUserLoginId> : Entity<TUserLoginId>
{
    public TUserLoginId UserLoginId { get; set; }
    public byte[] SecretKey { get; set; }
    public string? AuthenticatorCode { get; set; }
    public bool IsVerified { get; set; }

    public OtpAuthenticator()
    {
        UserLoginId = default!;
        SecretKey = Array.Empty<byte>();
    }

    public OtpAuthenticator(TUserLoginId userLoginId, byte[] secretKey, bool isVerified)
    {
        UserLoginId = userLoginId;
        SecretKey = secretKey;
        IsVerified = isVerified;
    }

    public OtpAuthenticator(TUserLoginId id, TUserLoginId userLoginId, byte[] secretKey, bool isVerified) : base(id)
    {
        UserLoginId = userLoginId;
        SecretKey = secretKey;
        IsVerified = isVerified;
    }
}

