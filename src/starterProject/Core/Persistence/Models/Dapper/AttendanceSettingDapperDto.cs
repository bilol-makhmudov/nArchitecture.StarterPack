using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class AttendanceSettingDapperDto : IDto
{
    public int Id { get; set; }
    public byte? BranchId { get; set; }
    public string? Name { get; set; }
    public decimal DailyWorkHours { get; set; }
    public decimal OvertimeLimit { get; set; }
    public decimal MealBreakOvertimeRequirement { get; set; }
    public bool? IsActive { get; set; }
}
