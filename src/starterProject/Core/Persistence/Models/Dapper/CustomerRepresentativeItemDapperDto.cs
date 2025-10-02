using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class CustomerRepresentativeItemDapperDto : IDto
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public string CustomerFirstName { get; set; } = default!;
    public string CustomerLastName { get; set; } = default!;
    public long EmployeeId { get; set; }
    public string EmployeeFirstName { get; set; } = default!;
    public string EmployeeLastName { get; set; } = default!;
    public bool IsPrimary { get; set; }
    public string? Note { get; set; }
    public bool? IsActive { get; set; }
}
