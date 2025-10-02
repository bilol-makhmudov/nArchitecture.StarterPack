using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class CustomerDapperDto : IDto
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? Email { get; set; } = default!;
    public string? GsmNumber { get; set; } = default!;
    public string? PassportNo { get; set; } = default!;
    public string? IdentityNo { get; set; } = default!;
    public bool? IsActive { get; set; } = true;
    public string? LksCode { get; set; }
    public required byte CustomerStateId { get; set; }
    public int? CompanyId { get; set; }
    public int? PartnerId { get; set; }

    public required byte CustomerTypeEnum { get; set; }
    public List<byte> CustomerTypeEnums { get; set; } = [];

    public virtual List<CustomerRepresentativeDapperDto> CustomerRepresentatives { get; set; } = [];
}
