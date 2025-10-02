using ArchForge.Core.Application.Responses;

namespace Application.Features.LoginGroups.Commands.Create;
public class CreatedLoginGroupResponse : IResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
}
