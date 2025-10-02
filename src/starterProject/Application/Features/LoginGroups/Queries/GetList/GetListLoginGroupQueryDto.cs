using ArchForge.Core.Application.Dtos;

namespace Application.Features.LoginGroups.Queries.GetList;
public class GetListLoginGroupQueryDto : IDto
{
    public bool? IsActive { get; set; }
}
