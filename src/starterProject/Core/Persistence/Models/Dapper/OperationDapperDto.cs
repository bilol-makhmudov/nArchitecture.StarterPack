using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class OperationDapperDto : IDto
{
    public long Id { get; set; }
    public byte? BranchId { get; set; }
    public string? Name { get; set; } 
    public byte CurrencyId { get; set; }
    public string? CurrencyName { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool InvoiceFlag { get; set; } = false;
    public string? Explanation { get; set; }
    public long? SalesResponsibleEmployeeId { get; set; }
    public string? SalesResponsibleEmployeeFullName { get; set; }
    public long? OperationResponsibleEmployeeId { get; set; }
    public string? OperationResponsibleEmployeeFullName { get; set; }
    public long? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
    public string? CreatedByFullName { get; set; }
    public long? ModifiedBy { get; set; }
    public string? ModifiedByFullName { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool? IsActive { get; set; }
    public bool? IsManagementApproved { get; set; } = false;
    public bool? IsAccountingApproved { get; set; } = false;


}

