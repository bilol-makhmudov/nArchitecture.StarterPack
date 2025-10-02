using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class CustomerTypeDapperDto : IDto
{
    public byte Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
}
