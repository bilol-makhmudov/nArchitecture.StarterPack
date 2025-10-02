using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class DamageSummaryDapperDto : IDto
{
    public long Id { get; set; }
    public long VehicleId { get; set; }
    public string? VehiclePlate { get; set; }

    public int? ReservationId { get; set; }
    public int? DamageTypeId { get; set; }
    public string? DamageTypeName { get; set; }

    public byte SeverityId { get; set; }
    public string? SeverityName { get; set; }

    public DateTime DamageDate { get; set; }
    public string? Location { get; set; }
    public string? Description { get; set; }

    public decimal? EstimatedRepairCost { get; set; }
    public decimal? ActualRepairCost { get; set; }

    public byte CurrencyId { get; set; }
    public string? CurrencyName { get; set; }

    public byte DamageStateId { get; set; }
    public string? StateName { get; set; }

    public bool IsDeleted { get; set; }
    public long TotalCount { get; set; }
}
