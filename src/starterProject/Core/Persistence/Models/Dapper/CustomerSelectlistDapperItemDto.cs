using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class CustomerSelectlistDapperItemDto : IDto
{
    public long Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? GsmNumber { get; set; }

    public string? FullName => $"{FirstName} {LastName}".Trim();
    public string? ContactName { get; set; }
    public string? ContactSurname { get; set; }
    public string? ContactFullName => $"{ContactName} {ContactSurname}".Trim();
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }

}
