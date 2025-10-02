using Application.Features.Auth.Constants;
using Application.Helpers.Models;
using Application.Services.Repositories;
using ArchForge.Core.Application.Rules;
using ArchForge.Core.CrossCuttingConcerns.Exception.Types;
using ArchForge.Core.Localization.Abstraction;
using ArchForge.Core.Security.Hashing;
using Domain.Entities;

namespace Application.Features.Auth.Rules;

public class AuthBusinessRules : BaseBusinessRules
{
    private readonly IUserLoginRepository _userRepository;
    private readonly ILocalizationService _localizationService;

    public AuthBusinessRules(IUserLoginRepository userRepository, ILocalizationService localizationService)
    {
        _userRepository = userRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, AuthMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task EmailAuthenticatorShouldBeExists(EmailAuthenticator? emailAuthenticator)
    {
        if (emailAuthenticator is null)
            await throwBusinessException(AuthMessages.EmailAuthenticatorDontExists);
    }

    public async Task OtpAuthenticatorShouldBeExists(OtpAuthenticator? otpAuthenticator)
    {
        if (otpAuthenticator is null)
            await throwBusinessException(AuthMessages.OtpAuthenticatorDontExists);
    }

    public async Task OtpAuthenticatorThatVerifiedShouldNotBeExists(OtpAuthenticator? otpAuthenticator)
    {
        if (otpAuthenticator is not null && otpAuthenticator.IsVerified)
            await throwBusinessException(AuthMessages.AlreadyVerifiedOtpAuthenticatorIsExists);
    }

    public async Task EmailAuthenticatorActivationKeyShouldBeExists(EmailAuthenticator emailAuthenticator)
    {
        if (emailAuthenticator.ActivationKey is null)
            await throwBusinessException(AuthMessages.EmailActivationKeyDontExists);
    }

    public async Task UserShouldBeExistsWhenSelected(UserLogin? user)
    {
        if (user == null)
            await throwBusinessException(AuthMessages.UserDontExists);
    }

    public async Task RefreshTokenShouldBeExists(RefreshToken? refreshToken)
    {
        if (refreshToken == null)
            await throwBusinessException(AuthMessages.RefreshDontExists);
    }

    public async Task RefreshTokenShouldBeActive(RefreshToken refreshToken)
    {
        if (refreshToken.RevokedDate != null && DateTime.UtcNow >= refreshToken.ExpirationDate)
            await throwBusinessException(AuthMessages.InvalidRefreshToken);
    }

    public async Task UserEmailShouldBeNotExists(string email)
    {
        bool doesExists = await _userRepository.AnyAsync(predicate: u => u.Email == email);
        if (doesExists)
            await throwBusinessException(AuthMessages.UserMailAlreadyExists);
    }

    public async Task UserPasswordShouldBeMatch(UserLogin user, string password)
    {
        if (!HashingHelper.VerifyPasswordHash(password, user!.PasswordHash, user.PasswordSalt))
            await throwBusinessException(AuthMessages.PasswordDontMatch);
    }

    public async Task UserEmailOrPhoneNumberShouldBeNotNull(UserLogin user)
    {
        if (string.IsNullOrEmpty(user.Email) && string.IsNullOrEmpty(user.GsmNumber))
            await throwBusinessException(AuthMessages.UserEmailOrPhoneNumberNotFound);
    }

    public async Task SendAuthenticationCodeShouldBeSuccess(ExternalServiceResponse response)
    {
        if (response.Success == false)
            await throwBusinessException(AuthMessages.VerificationCodeCouldNotBeSent);
    }

    public async Task AppSettingShouldBeExistWhenSelected(AppSetting? appSetting)
    {
        if (appSetting == null)
            await throwBusinessException(AuthMessages.UserDontExists);
    }
}
