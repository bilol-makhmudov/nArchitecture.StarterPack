using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class ReservationStateDapperDto : IDto
{
    public byte Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public byte SortOrder { get; set; }
}
