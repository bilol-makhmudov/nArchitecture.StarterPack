using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class CurrencyRateDapperDto : IDto
{
    public long Id { get; set; }
    public DateOnly Date { get; set; }
    public byte MainCurrencyId { get; set; }
    public string? MainCurrencyCode { get; set; }
    public List<CurrencyRateDetailDapperDto> Rates { get; set; } = [];
}


public class CurrencyRateDetailDapperDto : IDto
{
    public byte CurrencyId { get; set; }
    public string? CurrencyCode { get; set; }
    public decimal Rate { get; set; }
}
