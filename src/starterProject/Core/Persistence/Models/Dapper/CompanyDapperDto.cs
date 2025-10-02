using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class CompanyDapperDto : IDto
{
    public int Id { get; set; }
    public byte CompanyGroupId { get; set; }
    public string? CompanyGroupName { get; set; }
    public string? Name { get; set; }
    public string? TaxNumber { get; set; }
    public string? TaxOffice { get; set; }
    public string? TradeRegistryNumber { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
}
