using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class OperationSelectlistDapperItemDto : IDto
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public byte? BranchId { get; set; }
    public byte CurrencyId { get; set; }
    public string? CurrencyName { get; set; }

}
