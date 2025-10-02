using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class VehicleBrandDapperDto : IDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int SortOrder { get; set; }
    public bool? IsActive { get; set; }
}
