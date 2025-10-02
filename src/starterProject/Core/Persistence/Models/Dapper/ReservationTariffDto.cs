using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class ReservationTariffDto : IDto
{
    public int? TariffPricingId { get; set; }
    public int? TariffAssignmentId { get; set; }
    public int? TariffId { get; set; }
    public string? TariffName { get; set; }
    public string? CurrencySymbol { get; set; }
    public string? TariffTypeName { get; set; }
    public string? PricingModelName { get; set; }
    public string? AssignmentSource { get; set; }
    public decimal? Rate { get; set; }
    public decimal? CalculatedPrice { get; set; }
    public decimal? DistanceKm { get; set; }
    public decimal? Multiplier { get; set; }
}
