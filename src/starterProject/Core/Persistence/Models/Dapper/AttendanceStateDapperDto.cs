using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class AttendanceStateDapperDto : IDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Code { get; set; }
    public string? Description { get; set; }
    public bool IsWorkingDay { get; set; }
    public bool IsPaidLeave { get; set; }
    public bool? IsActive { get; set; }
}
