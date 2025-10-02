using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class MaintenanceDapperDto : IDto
{
    public long Id { get; set; }
    public long VehicleId { get; set; }
    public byte? BranchId { get; set; }
    public string? VehiclePlate { get; set; }
    public byte TypeId { get; set; }
    public string? TypeName { get; set; }
    public long? EmployeeId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; } 
    public decimal Cost { get; set; }
    public byte CurrencyId { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public byte StateId { get; set; }
    public string? StateName { get; set; }
    public string? EmployeeName { get; set; }
    public string? CurrencyName { get; set; }
    public string? CurrencySybmol { get; set; }
}
