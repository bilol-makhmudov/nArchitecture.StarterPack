using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class TireModelDapperDto : IDto
{
    public int Id { get; set; }
    public int TireBrandId { get; set; }
    public string? TireBrandName { get; set; }
    public string? Name { get; set; }
    public bool? IsActive { get; set; }
}
