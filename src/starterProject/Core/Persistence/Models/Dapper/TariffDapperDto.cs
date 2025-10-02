using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class TariffDapperDto : IDto
{
    public int? Id { get; set; }
    public byte? BranchId { get; set; }
    public string? Name { get; set; }
    public byte TariffTypeId { get; set; }
    public string? TariffTypeName { get; set; }
    public byte TariffStateId { get; set; }
    public string? TariffStateName { get; set; }
    public byte ServiceId { get; set; }
    public string? ServiceName { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public long CreatedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public DateTime CreatedDate { get; set; }
    public long? ModifiedBy { get; set; }
    public string? ModifiedByFullName { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool? IsActive { get; set; }
    public decimal? DiscountRate { get; set; }
    public string? ContractNo { get; set; }
}
