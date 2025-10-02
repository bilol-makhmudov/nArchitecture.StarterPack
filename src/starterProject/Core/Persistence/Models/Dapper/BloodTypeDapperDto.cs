using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class BloodTypeDapperDto : IDto
{
    public byte Id { get; set; }
    public string? Name { get; set; }
}
