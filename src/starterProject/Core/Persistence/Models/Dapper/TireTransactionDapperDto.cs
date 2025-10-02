using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class TireTransactionDapperDto : IDto
{
    public long TireTransactionId { get; set; }
    public byte TireTransactionTypeId { get; set; }
    public string? TireTransactionTypeName { get; set; }

    public string? SerialNumber { get; set; }
    public long VehicleId { get; set; }
    public string? VehiclePlate { get; set; }

    public int BrandId { get; set; }
    public string? BrandName { get; set; }

    public int ModelId { get; set; }
    public string? ModelName { get; set; }

    public string? Ebat { get; set; }
    public string? Note { get; set; }
    public string? CurrentKm { get; set; }
    public string? DeltaKm { get; set; }
    public DateTime ModifiedDate { get; set; }
}
