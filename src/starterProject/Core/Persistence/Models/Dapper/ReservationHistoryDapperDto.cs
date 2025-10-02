using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class ReservationHistoryDapperDto : IDto
{
    public long? Id { get; set; } = null;
    public long? ReservationId { get; set; }
    public byte? ActionId { get; set; }
    public string? ActionName { get; set; }
    public string? Explanation { get; set; }
    public long ModifiedBy { get; set; }
    public string ModifiedUserFullName { get; set; } = null!;
    public DateTime? ModifiedDate { get; set; }
}
