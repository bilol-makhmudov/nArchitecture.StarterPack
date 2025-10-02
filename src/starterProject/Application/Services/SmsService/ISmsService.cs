using Application.Helpers.Models;

namespace Application.Services.SmsService;
public interface ISmsService
{
    Task<ExternalServiceResponse> SendSmsAsync(string number, string message);
}
