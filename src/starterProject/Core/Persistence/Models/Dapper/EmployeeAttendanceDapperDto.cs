using ArchForge.Core.Application.Dtos;
using System.Globalization;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class EmployeeAttendanceDapperDto : IDto
{
    public long Id { get; set; }
    public long EmployeeId { get; set; }
    public int AttendanceSettingId { get; set; }
    public int AttendanceStateId { get; set; }
    public DateOnly AttendanceDate { get; set; }
    public decimal ScheduledHours { get; set; }
    public decimal ActualHoursWorked { get; set; }
    public decimal OvertimeHours { get; set; }
    public bool HasMealEntitlement { get; set; }
    public decimal CalculatedBonusHours { get; set; }
    public decimal EarnedAnnualLeaveHours { get; set; }
    public decimal DailyWorkHours { get; set; }
    public decimal OvertimeLimit { get; set; }  
    public decimal MealBreakOvertimeRequirement { get; set; }

    private string _entryTime = "00:00";
    public string EntryTime
    {
        get => _entryTime;
        set
        {
            if (TimeSpan.TryParse(value, CultureInfo.InvariantCulture, out var time))
                _entryTime = time.ToString(@"hh\:mm");
            else
                _entryTime = value;
        }
    }

    private string _exitTime = "00:00";
    public string ExitTime
    {
        get => _exitTime;
        set
        {
            if (TimeSpan.TryParse(value, CultureInfo.InvariantCulture, out var time))
                _exitTime = time.ToString(@"hh\:mm");
            else
                _exitTime = value;
        }
    }
    public string AttendanceSettingName { get; set; } = null!;
    public string AttendanceStateName { get; set; } = null!;
    public string PersonFullName { get; set; } = null!;
}
