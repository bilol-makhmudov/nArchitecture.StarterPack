using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class ReservationDetailDapperDto : IDto
{
    public long? Id { get; set; } = null;
    public long? ReservationId { get; set; }
    public byte ServiceId { get; set; }
    public string? ServiceName { get; set; }
    public byte Quantity { get; set; } = 1;
    public int? TariffId { get; set; }
    public string? TariffName { get; set; }
    public int? TariffPricingId { get; set; }
    public decimal? StartKm { get; set; }
    public decimal? EndKm { get; set; }
    public decimal? Multiplier { get; set; }
    public decimal? Rate { get; set; }
    public decimal? CalculatedPrice { get; set; }
    public decimal? ActualPrice { get; set; }
    public decimal? ActualPriceTRY { get; set; }
    public byte? PassengerCount { get; set; }
    public long? VehicleId { get; set; }
    public string? VehiclePlate { get; set; }
    public int? VehicleGroupId { get; set; }
    public string? VehicleGroupName { get; set; }
    public long? DriverEmployeeId { get; set; }
    public string? DriverEmployeeFullName { get; set; }
    public long? GuideEmployeeId { get; set; }
    public string? GuideEmployeeFullName { get; set; }
}
