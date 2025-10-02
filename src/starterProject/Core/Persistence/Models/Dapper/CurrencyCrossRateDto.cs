using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class CurrencyCrossRateDto : IDto
{
    public DateTime Date { get; set; }
    public byte FromCurrencyId { get; set; }
    public string? FromCurrencyCode { get; set; }
    public byte ToCurrencyId { get; set; }
    public string? ToCurrencyCode { get; set; }
    public decimal BuyingRate { get; set; }
    public decimal SellingRate { get; set; }
}
