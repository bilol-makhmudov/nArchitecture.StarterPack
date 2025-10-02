using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class CustomerContactDapperDto : IDto
{
    public long Id { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string? Title { get; set; }
    public string? Email { get; set; }
    public string? OtherPhoneNumber { get; set; }
    public string? GsmNumber { get; set; }
    public string? FaxNumber { get; set; }
    public string? Note { get; set; }
    public bool IsPrimary { get; set; }
}
