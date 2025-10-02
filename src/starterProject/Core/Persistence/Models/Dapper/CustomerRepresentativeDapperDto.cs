using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class CustomerRepresentativeDapperDto : IDto
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public long EmployeeId { get; set; }
    public bool IsPrimary { get; set; }
    public string? Note { get; set; }
}
