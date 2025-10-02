using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class TariffPricingListByReservationChoicesDapperDto : IDto
{
    public int? Id { get; set; }
    public int? TariffId { get; set; }
    public string? TariffName { get; set; }
    public string? TariffTypeName { get; set; }
    public string? PricingModelName { get; set; }
    public decimal Rate { get; set; }
    public string? CustomerName { get; set; }
    public string? CompanyName { get; set; }
    public string? VehicleGroupName { get; set; }
    public string? VehiclePlate { get; set; }
    public decimal TotalPrice { get; set; }

}
