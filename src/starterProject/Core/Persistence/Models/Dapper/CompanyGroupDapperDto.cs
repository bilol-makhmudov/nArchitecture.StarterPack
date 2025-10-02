using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class CompanyGroupDapperDto : IDto
{
    public byte Id { get; set; }
    public string? Name { get; set; }
    public int SortOrder { get; set; }
}
