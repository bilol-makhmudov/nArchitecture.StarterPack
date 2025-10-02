
using Google.Apis.Auth;

namespace ArchForge.Core.Security.Google;
public interface IGoogleTokenValidator
{
    Task<GoogleJsonWebSignature.Payload?> ValidateTokenAsync(string token);
}
