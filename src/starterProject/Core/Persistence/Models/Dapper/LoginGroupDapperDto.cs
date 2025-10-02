using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class LoginGroupDapperDto : IDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int? LogOutTimeParameter { get; set; }
    public bool? IsActive { get; set; }
}
