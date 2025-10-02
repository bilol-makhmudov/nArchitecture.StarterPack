using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class DamageDapperDto : IDto
{
    public int Id { get; set; }
    public long VehicleId { get; set; }
    public long? ReservationId { get; set; }
    public int DamageTypeId { get; set; }
    public byte SeverityId { get; set; }
    public DateTime DamageDate { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal? EstimatedRepairCost { get; set; }
    public decimal? ActualRepairCost { get; set; }
    public byte? CurrencyId { get; set; }
    public byte DamageStateId { get; set; }
    public string? Notes { get; set; }
    public string? DamageTypeName { get; set; }
    public string? CurrencyName { get; set; }
    public string? SeverityName { get; set; }
    public string? StateName { get; set; }
}
