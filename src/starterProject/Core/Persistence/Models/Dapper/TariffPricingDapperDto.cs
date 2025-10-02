using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class TariffPricingDapperDto : IDto
{
    public int? Id { get; set; }
    public int TariffId { get; set; }
    public string? TariffName { get; set; }
    public byte TariffStateId { get; set; }
    public string? TariffStateName { get; set; }
    public int PricingModelId { get; set; }
    public string? PricingModelName { get; set; }
    public byte CurrencyId { get; set; }
    public string? CurrencyName { get; set; }
    public decimal Rate { get; set; }
    public long CreatedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public DateTime CreatedDate { get; set; }
    public long? ModifiedBy { get; set; }
    public string? ModifiedByFullName { get; set; }
    public DateTime? ModifiedDate { get; set; }
}
