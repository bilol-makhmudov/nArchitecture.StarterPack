using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class VehicleDapperDto : IDto
{
    public long Id { get; set; }
    public byte? BranchId { get; set; }
    public byte? VehicleStateId { get; set; }
    public int? VehicleGroupId { get; set; }
    public int? VehicleTypeId { get; set; }
    public byte? FuelTypeId { get; set; }
    public int? VehicleBrandId { get; set; }
    public byte? TransmissionTypeId { get; set; }
    public string? Plate { get; set; }
    public int? ModelId { get; set; }
    public short? ModelYear { get; set; }
    public string? Extras { get; set; }
    public string? MotorNumber { get; set; }
    public string? ChasisNumber { get; set; }
    public string? Color { get; set; }
    public byte? SeatCount { get; set; }
    public byte? TireCount { get; set; }
    public short? LuggageCapacity { get; set; }
    public int? CurrentMileage { get; set; }
    public int? LastMaintenanceMileage { get; set; }
    public DateTime? LastMaintenanceDate { get; set; }
    public DateTime? LicensePlateIssueDate { get; set; }
    public DateTime? LicensePlateExpireDate { get; set; }
    public DateTime? InsuranceStartDate { get; set; }
    public DateTime? InsuranceEndDate { get; set; }
    public DateTime? LastInspectionDate { get; set; }
    public DateTime? NextInspectionDate { get; set; }
    public bool? IsActive { get; set; }
    public string? VehicleGroupName { get; set; }
    public string? VehicleTypeName { get; set; }
    public string? VehicleBrandName { get; set; }
    public string? ModelName { get; set; }
}
