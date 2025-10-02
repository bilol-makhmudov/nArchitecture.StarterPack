using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class ServiceDapperDto : IDto
{
    public byte Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool RequiresVehicle { get; set; }
    public bool RequiresDriver { get; set; }
    public bool RequiresGuide { get; set; }
    public int SortOrder { get; set; }
}
