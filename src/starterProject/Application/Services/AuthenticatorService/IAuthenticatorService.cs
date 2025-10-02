using Application.Helpers.Models;
using ArchForge.Core.Security.Enums;
using Domain.Entities;

namespace Application.Services.AuthenticatorService;

public interface IAuthenticatorService
{
    public Task<EmailAuthenticator> CreateEmailAuthenticator(UserLogin user);
    public Task<OtpAuthenticator> CreateOtpAuthenticator(UserLogin user);
    public Task<string> ConvertSecretKeyToString(byte[] secretKey);
    public Task<ExternalServiceResponse> SendAuthenticatorCode(UserLogin user, EnumAuthenticatorType? authenticatorType);
    public Task VerifyAuthenticatorCode(UserLogin user, string authenticatorCode, EnumAuthenticatorType? authenticatorType);
}
