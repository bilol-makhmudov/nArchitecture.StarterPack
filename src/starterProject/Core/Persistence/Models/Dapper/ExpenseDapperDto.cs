using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class ExpenseDapperDto : IDto
{
    public long? Id { get; set; }
    public long? ReservationId { get; set; }
    public int ExpenseTypeId { get; set; }
    public string? ExpenseTypeName { get; set; }
    public byte CurrencyId { get; set; }
    public string? CurrencyName { get; set; }
    public string? CurrencySymbol { get; set; }

    public decimal Amount { get; set; }
    public decimal? AmountTRY { get; set; }

    public string? Explanation { get; set; }
    public long CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? CreatedByFullName { get; set; }
    public long? ModifiedBy { get; set; }
    public string? ModifiedByFullName { get; set; }
    public DateTime? ModifiedDate { get; set; }
}
