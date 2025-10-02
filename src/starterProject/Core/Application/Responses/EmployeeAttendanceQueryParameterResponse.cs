namespace ArchForge.Core.Application.Responses;
public class EmployeeAttendanceQueryParameterResponse<T>
{
    public List<T> Data { get; set; } = new List<T>();
    public long TotalCount { get; set; }
    public decimal TotalActualHoursWorked { get; set; }
    public decimal TotalOvertimeHours { get; set; }
    public int TotalHasMealEntitlement { get; set; }
    public decimal TotalEarnedAnnualLeaveHours { get; set; }
    public decimal TotalDailyWorkHours { get; set; }
    public decimal TotalOvertimeLimit { get; set; }
    public decimal TotalMealBreakOvertimeRequirement { get; set; }
}
