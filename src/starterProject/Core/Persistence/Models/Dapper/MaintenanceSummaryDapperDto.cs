using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class MaintenanceSummaryDapperDto : IDto
{
    public long Id { get; set; }
    public long VehicleId { get; set; }
    public string? VehiclePlate { get; set; }
    public byte TypeId { get; set; }
    public string? TypeName { get; set; }
    public long? EmployeeId { get; set; }
    public string? EmployeeFullName { get; set; }
    public decimal Cost { get; set; }
    public byte CurrencyId { get; set; }
    public string? CurrencyCode { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public byte StateId { get; set; }
    public string? StateName { get; set; }
    public long TotalCount { get; set; }
}
