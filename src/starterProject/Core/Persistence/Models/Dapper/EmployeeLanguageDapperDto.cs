using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class EmployeeLanguageDapperDto : IDto
{
    public long EmployeeLanguageEmployeeId { get; set; }
    public byte LanguageId { get; set; }
    public string? LanguageName { get; set; }
}
