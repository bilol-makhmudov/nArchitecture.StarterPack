using ArchForge.Core.Application.Responses;

namespace Application.Helpers.Models;
public class ExternalServiceResponse : IResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
}
