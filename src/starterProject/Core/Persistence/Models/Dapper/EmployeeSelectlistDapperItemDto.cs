using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class EmployeeSelectlistDapperItemDto : IDto
{
    public long Id { get; set; }
    public string? FullName { get; set; }
    public byte? BranchId { get; set; }
}
