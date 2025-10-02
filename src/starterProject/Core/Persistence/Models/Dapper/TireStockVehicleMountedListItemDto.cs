using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class TireStockVehicleMountedListItemDto : IDto
{
    public long? VehicleId { get; set; }
    public byte? TirePositionId { get; set; }
    public string? StockResource { get; set; }
    public string? SerialNumber { get; set; }
    public string? CompanyName { get; set; }

}
