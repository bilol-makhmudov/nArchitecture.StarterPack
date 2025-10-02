using Application.Features.Auth.Rules;
using Application.Services.AuthenticatorService;
using Application.Services.AuthService;
using Application.Services.Repositories;
using Application.Services.UsersService;
using ArchForge.Core.Application.Dtos;
using ArchForge.Core.Security.Enums;
using ArchForge.Core.Security.JWT;
using Domain.Entities;
using MediatR;

namespace Application.Features.Auth.Commands.Login;

public class LoginCommand : IRequest<LoggedResponse>
{
    public UserForLoginDto UserForLoginDto { get; set; }
    public string IpAddress { get; set; }

    public LoginCommand()
    {
        UserForLoginDto = null!;
        IpAddress = string.Empty;
    }

    public LoginCommand(UserForLoginDto userForLoginDto, string ipAddress)
    {
        UserForLoginDto = userForLoginDto;
        IpAddress = ipAddress;
    }

    public class LoginCommandHandler : IRequestHandler<LoginCommand, LoggedResponse>
    {
        private readonly AuthBusinessRules _authBusinessRules;
        private readonly IAuthenticatorService _authenticatorService;
        private readonly IAppSettingRepository _appSettingRepository;
        private readonly IAuthService _authService;
        private readonly IUserLoginService _userService;

        public LoginCommandHandler(
            IUserLoginService userService,
            IAuthService authService,
            AuthBusinessRules authBusinessRules,
            IAppSettingRepository appSettingRepository,
            IAuthenticatorService authenticatorService
        )
        {
            _userService = userService;
            _authService = authService;
            _authBusinessRules = authBusinessRules;
            _authenticatorService = authenticatorService;
            _appSettingRepository = appSettingRepository;
        }

        public async Task<LoggedResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            UserLogin? user = await _userService.GetAsync(
                predicate: u => u.Email == request.UserForLoginDto.Email,
                cancellationToken: cancellationToken
            );
            await _authBusinessRules.UserShouldBeExistsWhenSelected(user);
            await _authBusinessRules.UserPasswordShouldBeMatch(user!, request.UserForLoginDto.Password);

            var appSetting = await _appSettingRepository.GetAsync(p => p.ApplicationId == request.UserForLoginDto.ApplicationId);
            await _authBusinessRules.AppSettingShouldBeExistWhenSelected(appSetting);

            var authenticatorType = (EnumAuthenticatorType)appSetting!.AuthenticatorTypeEnum;

            LoggedResponse loggedResponse = new()
            {
                RequiredAuthenticatorType = authenticatorType
            };

            if (authenticatorType != EnumAuthenticatorType.None)
            {
                if (request.UserForLoginDto.AuthenticatorCode is null)
                {
                    await _authBusinessRules.UserEmailOrPhoneNumberShouldBeNotNull(user!);
                    var result = await _authenticatorService.SendAuthenticatorCode(user!, authenticatorType);
                    await _authBusinessRules.SendAuthenticationCodeShouldBeSuccess(result);
                    return loggedResponse;
                }

                await _authenticatorService.VerifyAuthenticatorCode(user!, request.UserForLoginDto.AuthenticatorCode, authenticatorType);
            }

            AccessToken createdAccessToken = await _authService.CreateAccessToken(user!, appSetting);

            Domain.Entities.RefreshToken createdRefreshToken = await _authService.CreateRefreshToken(user!, request.IpAddress, request.UserForLoginDto.ApplicationId);
            Domain.Entities.RefreshToken addedRefreshToken = await _authService.AddRefreshToken(createdRefreshToken);
            await _authService.DeleteOldRefreshTokens(user!.Id, request.UserForLoginDto.ApplicationId);

            loggedResponse.AccessToken = createdAccessToken;
            loggedResponse.RefreshToken = addedRefreshToken;
            return loggedResponse;
        }
    }
}
