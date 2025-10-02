using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class EmployeeNoteDapperDto : IDto
{
    public long Id { get; set; }
    public long EmployeeId { get; set; }
    public string? Note { get; set; }
    public DateTime ModifiedDate { get; set; }
    public string? ModifiedUser { get; set; }

}
