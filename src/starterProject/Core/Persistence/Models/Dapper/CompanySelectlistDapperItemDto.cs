using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class CompanySelectlistDapperItemDto : IDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
}

