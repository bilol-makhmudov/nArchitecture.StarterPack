using ArchForge.Core.Application.Responses;
using ArchForge.Core.Security.JWT;

namespace Application.Features.Users.Commands.UpdateFromAuth;

public class UpdatedUserFromAuthResponse : IResponse
{
    public long Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public AccessToken AccessToken { get; set; }

    public UpdatedUserFromAuthResponse()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        Email = string.Empty;
        AccessToken = null!;
    }

    public UpdatedUserFromAuthResponse(long id, string firstName, string lastName, string email, AccessToken accessToken)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        AccessToken = accessToken;
    }
}
