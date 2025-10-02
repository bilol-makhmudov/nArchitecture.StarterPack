using ArchForge.Core.Application.Responses;

namespace Application.Features.LoginGroups.Commands.Update;
public class UpdatedLoginGroupResponse : IResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
}
