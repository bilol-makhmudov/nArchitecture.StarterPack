using ArchForge.Core.Persistence.Repositories;

namespace ArchForge.Core.Security.Entities;
public class RefreshToken<TId, TUserLoginId, TApplicationId> : Entity<TId>
{
    public TUserLoginId UserLoginId { get; set; }
    public TApplicationId ApplicationId { get; set; }
    public string Token { get; set; }
    public DateTime ExpirationDate { get; set; }
    public string CreatedByIp { get; set; }
    public DateTime? RevokedDate { get; set; }
    public string? RevokedByIp { get; set; }
    public string? ReplacedByToken { get; set; }
    public string? ReasonRevoked { get; set; }

    public RefreshToken()
    {
        UserLoginId = default!;
        ApplicationId = default!;
        Token = string.Empty;
        CreatedByIp = string.Empty;
    }

    public RefreshToken(TUserLoginId userLoginId, TApplicationId applicationId, string token, DateTime expirationDate, string createdByIp)
    {
        UserLoginId = userLoginId;
        ApplicationId = applicationId;
        Token = token;
        ExpirationDate = expirationDate;
        CreatedByIp = createdByIp;
    }

    public RefreshToken(TId id, TUserLoginId userLoginId, TApplicationId applicationId, string token, DateTime expirationDate, string createdByIp) : base(id)
    {
        UserLoginId = userLoginId;
        ApplicationId = applicationId;
        Token = token;
        ExpirationDate = expirationDate;
        CreatedByIp = createdByIp;
    }
}
