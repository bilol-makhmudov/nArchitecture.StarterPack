using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class EmployeeServiceDapperDto : IDto
{
    public long EmployeeServiceEmployeeId { get; set; }
    public byte ServiceId { get; set; }
    public string? ServiceName { get; set; }
}
