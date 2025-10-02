using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class EmployeeSummaryDapperDto : IDto
{
    public long Id { get; set; }
    public long TotalCount { get; set; }
    public byte? BranchId { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? GsmNumber { get; set; }
    public string? OtherPhoneNumber { get; set; }
    public string? EmployeeTypeName { get; set; }
    public string? BirthDate { get; set; }
    public bool CanLimousineDrive { get; set; }
    public bool? IsActive { get; set; }
    public string? EmployeeLanguages { get; set; }
    public string? EmployeeDrivingLicences { get; set; }
    public string? EmployeeServices { get; set; }
}
