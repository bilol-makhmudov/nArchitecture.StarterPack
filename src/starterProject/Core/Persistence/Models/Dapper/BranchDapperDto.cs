using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class BranchDapperDto : IDto
{
    public byte Id { get; set; }
    public string? Name { get; set; }
    public string? Code { get; set; }
    public int? BranchEnum { get; set; }
    public byte? SortOrder { get; set; }
    public bool? IsActive { get; set; }
}
