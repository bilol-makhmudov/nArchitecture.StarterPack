using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class AuthenticatorTypeDapperDto : IDto
{
    public byte AuthenticatorTypeId { get; set; }
    public string? Name { get; set; }
}
