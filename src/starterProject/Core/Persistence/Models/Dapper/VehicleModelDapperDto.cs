using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class VehicleModelDapperDto : IDto
{
    public int Id { get; set; }
    public int VehicleBrandId { get; set; }
    public string? VehicleBrandName { get; set; }
    public string? Name { get; set; }
    public bool? IsActive { get; set; }
}
