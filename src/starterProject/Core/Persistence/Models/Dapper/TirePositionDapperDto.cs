using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class TirePositionDapperDto : IDto
{
    public byte Id { get; set; }
    public string Name { get; set; } = default!;
    public byte TireCount { get; set; }
    public string Description { get; set; } = default!;
}
