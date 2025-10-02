using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class TireStockDapperDto : IDto
{
    public long Id { get; set; }
    public int BrandId { get; set; }
    public string BrandName { get; set; } = default!;

    public int ModelId { get; set; }
    public string ModelName { get; set; } = default!;

    public string Ebat { get; set; } = default!;
    public long CompanyId { get; set; }
    public string CompanyName { get; set; } = default!;

    public int TotalCount { get; set; }
    public int AvailableCount { get; set; }
    public int MountedCount { get; set; }
}
