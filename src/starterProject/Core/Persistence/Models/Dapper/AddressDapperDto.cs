using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class AddressDapperDto : IDto
{
    public long Id { get; set; }
    public long? PersonId { get; set; }
    public string? PersonFullName { get; set; }
    public int? CompanyId { get; set; }
    public string? CompanyName { get; set; }
    public int AddressGroupId { get; set; }
    public string? AddressGroupName { get; set; }
    public byte AddressTypeId { get; set; }
    public string? AddressTypeName { get; set; }
    public int CityId { get; set; }
    public string? CityName { get; set; }
    public string? StreetAddress { get; set; }
    public string? PostalCode { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? Note { get; set; }
    public bool? IsActive { get; set; }
}
