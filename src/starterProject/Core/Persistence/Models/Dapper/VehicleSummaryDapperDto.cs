using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class VehicleSummaryDapperDto : IDto
{
    public long Id { get; set; }
    public byte? BranchId { get; set; }
    public long TotalCount { get; set; }
    public string? Plate { get; set; }
    public string? VehicleGroupName { get; set; }
    public string? VehicleTypeName { get; set; }
    public string? VehicleBrandName { get; set; }
    public string? VehicleStateName { get; set; }
    public byte? VehicleStateId { get; set; }
    public string? ModelName { get; set; }
}
