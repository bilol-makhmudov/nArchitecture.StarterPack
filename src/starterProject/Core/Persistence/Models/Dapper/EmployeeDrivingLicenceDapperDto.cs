using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class EmployeeDrivingLicenceDapperDto : IDto
{
    public long EmployeeDrivingLicenceEmployeeId { get; set; }
    public byte DrivingLicenceId { get; set; }
    public string? DrivingLicenceName { get; set; }
}
