namespace ArchForge.Core.Persistence.Models.ColumnMappings;

public static class EmployeeAttendanceSummaryDapperColumnMappings
{
    public static readonly Dictionary<string, ColumnMapping> Mappings = new(StringComparer.OrdinalIgnoreCase)
    {
        { "AttendanceDate", new ColumnMapping(
            clientColumnName: "AttendanceDate",
            dbColumnName: "ea.AttendanceDate",
            queryCoulumnName: "AttendanceDate",
            includeNullOnEmptyString: false,
            dataType:"date")
        },
        { "EntryTime", new ColumnMapping(
            clientColumnName: "EntryTime",
            dbColumnName: "ea.EntryTime",
            queryCoulumnName: "EntryTime",
            includeNullOnEmptyString: false,
            dataType:"string")
        },
        { "ScheduledHoursTime", new ColumnMapping(
            clientColumnName: "ScheduledHoursTime",
            dbColumnName: "ea.ScheduledHours",
            queryCoulumnName: "ScheduledHoursTime",
            includeNullOnEmptyString: false,
            dataType:"string")
        },
        { "ActualHoursWorkedTime", new ColumnMapping(
            clientColumnName: "ActualHoursWorkedTime",
            dbColumnName: "ea.ActualHoursWorked",
            queryCoulumnName: "ActualHoursWorkedTime",
            includeNullOnEmptyString: false,
            dataType:"string")
        },
        { "OvertimeHoursTime", new ColumnMapping(
            clientColumnName: "OvertimeHoursTime",
            dbColumnName: "ea.OvertimeHours",
            queryCoulumnName: "OvertimeHoursTime",
            includeNullOnEmptyString: false,
            dataType:"string")
        },
        { "CalculatedBonusHoursTime", new ColumnMapping(
            clientColumnName: "CalculatedBonusHoursTime",
            dbColumnName: "ea.CalculatedBonusHours",
            queryCoulumnName: "CalculatedBonusHoursTime",
            includeNullOnEmptyString: false,
            dataType:"string")
        },
        { "EarnedAnnualLeaveHoursTime", new ColumnMapping(
            clientColumnName: "EarnedAnnualLeaveHoursTime",
            dbColumnName: "ea.EarnedAnnualLeaveHours",
            queryCoulumnName: "EarnedAnnualLeaveHoursTime",
            includeNullOnEmptyString: false,
            dataType:"string")
        },
        { "DailyWorkHoursTime", new ColumnMapping(
            clientColumnName : "DailyWorkHoursTime",
            dbColumnName : "ea.DailyWorkHours",
            queryCoulumnName : "DailyWorkHoursTime",
            includeNullOnEmptyString : false,
            dataType : "string") 
        },
        { "OvertimeLimitTime", new ColumnMapping(
            clientColumnName : "OvertimeLimitTime", 
            dbColumnName : "ea.OvertimeLimit",
            queryCoulumnName : "OvertimeLimitTime", 
            includeNullOnEmptyString : false, 
            dataType : "string") 
        },
        { "MealBreakOvertimeRequirementTime", new ColumnMapping(
            clientColumnName : "MealBreakOvertimeRequirementTime",
            dbColumnName : "ea.MealBreakOvertimeRequirement", 
            queryCoulumnName : "MealBreakOvertimeRequirementTime",
            includeNullOnEmptyString : false, 
            dataType : "string") 
        },
        { "AttendanceSettingName", new ColumnMapping(
            clientColumnName : "AttendanceSettingName",
            dbColumnName : "astg.Name",
            queryCoulumnName : "AttendanceSettingName",
            includeNullOnEmptyString : false, 
            dataType : "string") 
        },
        { "AttendanceStateName", new ColumnMapping(
            clientColumnName : "AttendanceStateName",
            dbColumnName : "ast.Name",
            queryCoulumnName : "AttendanceStateName",
            includeNullOnEmptyString : false, 
            dataType : "string")
        },
        { "PersonFullName", new ColumnMapping(
            clientColumnName: "PersonFullName",
            dbColumnName: "LTRIM(RTRIM(COALESCE(p.FirstName,'') + ' ' + COALESCE(p.LastName,'')))",
            queryCoulumnName: "LTRIM(RTRIM(COALESCE(p.FirstName,'') + ' ' + COALESCE(p.LastName,'')))",
            includeNullOnEmptyString: false,
            dataType: "string")
        }
    };

    public static ColumnMapping GetValueOrDefault(string key)
    {
        if (Mappings.TryGetValue(key, out var value))
        {
            return value;
        }
        else
        {
            return new ColumnMapping("DefaultClientName", "DefaultDbColumnName");
        }
    }
}
