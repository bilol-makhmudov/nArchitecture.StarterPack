using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class AuthProviderDapperDto : IDto
{
    public byte AuthProviderId { get; set; }
    public string? Name { get; set; }
}
