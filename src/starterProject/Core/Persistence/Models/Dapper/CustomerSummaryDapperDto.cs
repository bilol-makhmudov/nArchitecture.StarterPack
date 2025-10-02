using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class CustomerSummaryDapperDto : IDto
{
    public long Id { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? GsmNumber { get; set; }
    public string? CustomerStateName { get; set; }

    public string? CompanyName { get; set; }
    public string? PrimaryContact { get; set; }
    public string? PrimaryRepresentative { get; set; }
    public long? TotalCount { get; set; }
}
