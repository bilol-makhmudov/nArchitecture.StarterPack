using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class EmployeePictureDapperDto : IDto
{
    public long EmployeePictureEmployeeId { get; set; }
    public byte[]? Photo { get; set; }
    public string? FileName { get; set; }
    public string? ContentType { get; set; }
}
