using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class ReservationReportDapperDto : IDto
{
    public long Id { get; set; }
    public byte? BranchId { get; set; }
    public long? CustomerId { get; set; }
    public int? CompanyId { get; set; }
    public string? CustomerCompanyName { get; set; }
    public string? CustomerName { get; set; }
    public string? CompanyName { get; set; }

    public DateOnly StartDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public DateOnly EndDate { get; set; }
    public TimeOnly EndTime { get; set; }
    public string? StartAddress { get; set; }
    public string? EndAddress { get; set; }
    public IEnumerable<ExpenseDapperDto> Expenses { get; set; } = [];
}
