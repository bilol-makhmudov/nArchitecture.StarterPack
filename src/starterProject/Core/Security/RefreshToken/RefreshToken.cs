namespace ArchForge.Core.Security.RefreshToken;
public class RefreshToken
{
    public string Token { get; set; }
    public DateTime ExpirationDate { get; set; }

    public RefreshToken()
    {
        Token = string.Empty;
    }

    public RefreshToken(string token, DateTime expirationDate)
    {
        Token = token;
        ExpirationDate = expirationDate;
    }
}
