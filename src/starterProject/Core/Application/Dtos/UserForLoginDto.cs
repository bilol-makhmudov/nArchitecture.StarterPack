using System.Text.Json.Serialization;

namespace ArchForge.Core.Application.Dtos;
public class UserForLoginDto : IDto
{
    public string? UserName { get; set; }

    public string? Email { get; set; }

    public string Password { get; set; }

    public string? AuthenticatorCode { get; set; }

    [JsonIgnore]
    public int ApplicationId { get; set; } = 1;

    public UserForLoginDto()
    {
        UserName = string.Empty;
        Email = string.Empty;
        Password = string.Empty;
    }

    public UserForLoginDto(string userName, string password, string email)
    {
        UserName = userName;
        Password = password;
        Email = email;
    }
}
