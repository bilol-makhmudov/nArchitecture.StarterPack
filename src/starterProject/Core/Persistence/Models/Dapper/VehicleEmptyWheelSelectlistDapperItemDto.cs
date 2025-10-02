using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class VehicleEmptyWheelSelectlistDapperItemDto : IDto
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public string? Plate { get; set; }
    public List<EmptyWheelInfoDto> EmptyWheels { get; set; } = [];
}

public class EmptyWheelInfoDto : IDto
{
    public byte TirePositionId { get; set; }
    public int EmptyWheelCount { get; set; }
}
