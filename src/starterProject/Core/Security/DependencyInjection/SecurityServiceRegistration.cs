using ArchForge.Core.Security.EmailAuthenticator;
using ArchForge.Core.Security.Google;
using ArchForge.Core.Security.JWT;
using ArchForge.Core.Security.OtpAuthenticator;
using ArchForge.Core.Security.OtpAuthenticator.OtpNet;
using Microsoft.Extensions.DependencyInjection;

namespace ArchForge.Core.Security.DependencyInjection;
public static class SecurityServiceRegistration
{
    public static IServiceCollection AddSecurityServices<TUserLoginId, TLoginGroupId, TBranchId, TAppPermissionId, TRefreshTokenId>(
        this IServiceCollection services,
        TokenOptions tokenOptions
    )
    {
        services.AddScoped<
            ITokenHelper<TUserLoginId, TLoginGroupId, TBranchId, TAppPermissionId, TRefreshTokenId>,
            JwtHelper<TUserLoginId, TLoginGroupId, TBranchId, TAppPermissionId, TRefreshTokenId>
        >(_ => new JwtHelper<TUserLoginId, TLoginGroupId, TBranchId, TAppPermissionId, TRefreshTokenId>(tokenOptions));
        services.AddScoped<IEmailAuthenticatorHelper, EmailAuthenticatorHelper>();
        services.AddScoped<IOtpAuthenticatorHelper, OtpNetOtpAuthenticatorHelper>();
        services.AddScoped<IGoogleTokenValidator, GoogleTokenValidator>();
        return services;
    }
}

