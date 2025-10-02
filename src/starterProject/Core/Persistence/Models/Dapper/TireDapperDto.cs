using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class TireDapperDto : IDto
{
    public long Id { get; set; }
    public string Ebat { get; set; } = default!;
    public int TireBrandId { get; set; }
    public string TireBrandName { get; set; } = default!;
    public int ModelId { get; set; }
    public string ModelName { get; set; } = default!;
    public string? Pattern { get; set; }
    public string WeightIndex { get; set; } = default!;
    public string SpeedIndex { get; set; } = default!;
    public bool IsActive { get; set; }
}
