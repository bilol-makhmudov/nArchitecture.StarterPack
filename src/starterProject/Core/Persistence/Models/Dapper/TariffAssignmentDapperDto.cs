using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class TariffAssignmentDapperDto : IDto
{
    public int? Id { get; set; }
    public int TariffId { get; set; }
    public string? TariffName { get; set; }
    public long? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public int? CompanyId { get; set; }
    public string? CompanyName { get; set; }
    public long? VehicleId { get; set; }
    public string? VehiclePlate { get; set; }
    public int? VehicleGroupId { get; set; }
    public string? VehicleGroupName { get; set; }
    public long? OperationId { get; set; }
    public string? OperationName { get; set; }
    public long CreatedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public DateTime CreatedDate { get; set; }
    public long? ModifiedBy { get; set; }
    public string? ModifiedByFullName { get; set; }
    public DateTime? ModifiedDate { get; set; }
}
