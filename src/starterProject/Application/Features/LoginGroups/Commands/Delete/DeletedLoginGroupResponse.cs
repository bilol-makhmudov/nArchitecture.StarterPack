using ArchForge.Core.Application.Responses;

namespace Application.Features.LoginGroups.Commands.Delete;
public class DeletedLoginGroupResponse : IResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
}
