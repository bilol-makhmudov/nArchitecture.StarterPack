using ArchForge.Core.Security.Enums;
using System.Text.Json.Serialization;

namespace ArchForge.Core.Application.Dtos;
public class UserForRegisterDto : IDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string Email { get; set; } = default!;
    public EnumUserLoginState Status { get; set; }
    public EnumAuthProvider AuthProvider { get; set; }

    [JsonIgnore]
    public string Password { get; set; } = default!;

    [JsonIgnore]
    public int ApplicationId { get; set; } = 1;

}
