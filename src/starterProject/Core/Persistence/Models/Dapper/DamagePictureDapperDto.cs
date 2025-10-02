using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class DamagePictureDapperDto : IDto
{
    public long Id { get; set; }
    public long DamageId { get; set; }
    public byte[] Content { get; set; } = [];
    public string? FileName { get; set; }
    public string? ContentType { get; set; }
    public string? Description { get; set; }
    public int Order { get; set; }
    public bool IsPrimary { get; set; }
}
