using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class CustomerListDapperDto : IDto
{
    public long Id { get; set; }
    public string? FullName { get; set; }
    public string? PrimaryContact { get; set; }
    public string? PrimaryRepresentative { get; set; }
    
    public virtual List<CustomerContactDapperDto> CustomerContacts { get; set; } = [];
    public virtual List<CustomerRepresentativeDapperDto> CustomerRepresentatives { get; set; } = [];
}
