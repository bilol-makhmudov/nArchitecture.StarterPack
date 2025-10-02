namespace ArchForge.Core.Persistence.Models.Dapper;
public class TireStockSummaryDapperDto
{
    public long Id { get; set; }
    public int BrandId { get; set; }
    public string? BrandName { get; set; }
    public int ModelId { get; set; }
    public string? ModelName { get; set; }
    public string? Ebat { get; set; }
    public int CompanyId { get; set; }
    public string? CompanyName { get; set; }
    public byte TireStateId { get; set; }
    public string? TireStateName { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string? DOTCode { get; set; }
    public int? TotalKilometers { get; set; }
    public byte BranchId { get; set; }
    public string? BranchName { get; set; }
    public long? VehicleId { get; set; }
    public string? Plate { get; set; }
    public long TotalCount { get; set; }
}
