using ArchForge.Core.Application.Responses;

namespace Application.Features.LoginGroups.Queries.GetById;
public class GetByIdLoginGroupResponse : IResponse
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int? LogOutTimeParameter { get; set; }
    public bool? IsActive { get; set; }
    public IEnumerable<int> AssignedAppPermissionIds { get; set; } = [];
}
