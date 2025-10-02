using Application.Helpers.Pipelines.Authorization;
using Application.Services.AuthenticatorService;
using Application.Services.AuthService;
using Application.Services.UsersService;
using ArchForge.Core.Application.Pipelines.Caching;
using ArchForge.Core.Application.Pipelines.Logging;
using ArchForge.Core.Application.Pipelines.Transaction;
using ArchForge.Core.Application.Pipelines.Validation;
using ArchForge.Core.Application.Rules;
using ArchForge.Core.CrossCuttingConcerns.Logging.Abstraction;
using ArchForge.Core.CrossCuttingConcerns.Logging.Configurations;
using ArchForge.Core.CrossCuttingConcerns.Logging.Serilog.File;
using ArchForge.Core.Localization.Resource.Yaml.DependencyInjection;
using ArchForge.Core.Mailing;
using ArchForge.Core.Security.DependencyInjection;
using ArchForge.Core.Security.JWT;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        SmtpSettings smtpSettings,
        FileLogConfiguration fileLogConfiguration,
        TokenOptions tokenOptions
    )
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            configuration.AddOpenBehavior(typeof(AuthorizationBehavior<,>));
            configuration.AddOpenBehavior(typeof(CachingBehavior<,>));
            configuration.AddOpenBehavior(typeof(CacheRemovingBehavior<,>));
            configuration.AddOpenBehavior(typeof(LoggingBehavior<,>));
            configuration.AddOpenBehavior(typeof(RequestValidationBehavior<,>));
            configuration.AddOpenBehavior(typeof(TransactionScopeBehavior<,>));
        });

        services.AddSubClassesOfType(Assembly.GetExecutingAssembly(), typeof(BaseBusinessRules));

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddSingleton<ISmtpService, SmtpManager>(_ => new SmtpManager(smtpSettings));
        services.AddSingleton<ILogger, SerilogFileLogger>(_ => new SerilogFileLogger(fileLogConfiguration));

        services.AddScoped<IAuthService, AuthManager>();
        services.AddScoped<IAuthenticatorService, AuthenticatorManager>();
        services.AddScoped<IUserLoginService, UserLoginManager>();

        services.AddYamlResourceLocalization();

        services.AddSecurityServices<long, int, byte, int, long>(tokenOptions);

        return services;
    }

    public static IServiceCollection AddSubClassesOfType(
        this IServiceCollection services,
        Assembly assembly,
        Type type,
        Func<IServiceCollection, Type, IServiceCollection>? addWithLifeCycle = null
    )
    {
        var types = assembly.GetTypes().Where(t => t.IsSubclassOf(type) && type != t).ToList();
        foreach (Type? item in types)
            if (addWithLifeCycle == null)
                services.AddScoped(item);
            else
                addWithLifeCycle(services, type);
        return services;
    }
}
