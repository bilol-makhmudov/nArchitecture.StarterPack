using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class ReservationSummaryDapperDto : IDto
{
    public long Id { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public string? SetupNote { get; set; }
    public string? Explanation { get; set; }
    public long? CustomerId { get; set; } = null!;
    public string CustomerFullName { get; set; } = null!;
    public string? StartAddress { get; set; }
    public string? EndAddress { get; set; }
    public string ReservationStateName { get; set; } = null!;
    public long TotalCount { get; set; }

}
