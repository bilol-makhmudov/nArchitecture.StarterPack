using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class VehicleSelectlistDapperItemDto : IDto
{
    public long Id { get; set; }
    public byte? BranchId { get; set; }
    public string? Name { get; set; }
    public string? Plate { get; set; }

}
