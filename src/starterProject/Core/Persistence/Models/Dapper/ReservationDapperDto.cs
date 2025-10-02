using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class ReservationDapperDto : IDto
{
    public long Id { get; set; }
    public byte? BranchId { get; set; }
    public long? CustomerId { get; set; }
    public int? CompanyId { get; set; }
    public string? CustomerCompanyName { get; set; }
    public string? CustomerName { get; set; }
    public string? CompanyName { get; set; }

    public byte? PreferredLanguageId { get; set; }
    public string? PreferredLanguageName { get; set; }

    public DateOnly StartDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public DateOnly EndDate { get; set; }
    public TimeOnly EndTime { get; set; }

    public DateTime? StartDateTime { get; set; }
    public DateTime? EndDateTime { get; set; }
    public string? StartAddress { get; set; }
    public string? EndAddress { get; set; }
    public string? SetupNote { get; set; }
    public string? Explanation { get; set; }
    public byte ReservationStateId { get; set; }
    public string ReservationStateName { get; set; } = null!;
    public long CreatedBy { get; set; }
    public string CreatedUserFullName { get; set; } = null!;
    public DateTime? CreatedDate { get; set; }
    public bool? IsIndividual { get; set; }

    public long? OperationId { get; set; }
    public string? OperationName { get; set; }
    public byte? CurrencyId { get; set; }
    public string? CurrencyCode { get; set; }
    public string? CurrencySymbol { get; set; }

    public int? StartCityId { get; set; }
    public string? StartCityName { get; set; }
    public int? EndCityId { get; set; }
    public string? EndCityName { get; set; }

    public string? ReservationServices { get; set; }

    public long? TotalCount { get; set; }
}
