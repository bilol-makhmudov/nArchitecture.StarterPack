using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class DrivingLicenceDapperDto : IDto
{
    public byte Id { get; set; }
    public string? Code { get; set; }
}
