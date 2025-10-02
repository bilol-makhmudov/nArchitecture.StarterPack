using Application.Helpers.Models;
using Application.Services.Repositories;
using Application.Services.SmsService;
using ArchForge.Core.CrossCuttingConcerns.Exception.Types;
using ArchForge.Core.Mailing;
using ArchForge.Core.Security.EmailAuthenticator;
using ArchForge.Core.Security.Enums;
using ArchForge.Core.Security.OtpAuthenticator;
using Domain.Entities;

namespace Application.Services.AuthenticatorService;

public class AuthenticatorManager : IAuthenticatorService
{
    private readonly IEmailAuthenticatorHelper _emailAuthenticatorHelper;
    private readonly IEmailAuthenticatorRepository _emailAuthenticatorRepository;
    private readonly ISmtpService _smtpService;
    private readonly ISmsService _smsService;
    private readonly IOtpAuthenticatorHelper _otpAuthenticatorHelper;
    private readonly IOtpAuthenticatorRepository _otpAuthenticatorRepository;

    public AuthenticatorManager(
        IEmailAuthenticatorHelper emailAuthenticatorHelper,
        IEmailAuthenticatorRepository emailAuthenticatorRepository,
        ISmtpService smtpService,
        ISmsService smsService,
        IOtpAuthenticatorHelper otpAuthenticatorHelper,
        IOtpAuthenticatorRepository otpAuthenticatorRepository
    )
    {
        _emailAuthenticatorHelper = emailAuthenticatorHelper;
        _emailAuthenticatorRepository = emailAuthenticatorRepository;
        _smtpService = smtpService;
        _smsService = smsService;
        _otpAuthenticatorHelper = otpAuthenticatorHelper;
        _otpAuthenticatorRepository = otpAuthenticatorRepository;
    }

    public async Task<EmailAuthenticator> CreateEmailAuthenticator(UserLogin user)
    {
        EmailAuthenticator emailAuthenticator =
            new()
            {
                UserLoginId = user.Id,
                ActivationKey = await _emailAuthenticatorHelper.CreateEmailActivationKey(),
                IsVerified = false
            };
        return emailAuthenticator;
    }

    public async Task<OtpAuthenticator> CreateOtpAuthenticator(UserLogin user)
    {
        OtpAuthenticator otpAuthenticator =
            new()
            {
                UserLoginId = user.Id,
                SecretKey = await _otpAuthenticatorHelper.GenerateSecretKey(),
                IsVerified = false
            };
        return otpAuthenticator;
    }

    public async Task<string> ConvertSecretKeyToString(byte[] secretKey)
    {
        string result = await _otpAuthenticatorHelper.ConvertSecretKeyToString(secretKey);
        return result;
    }

    public async Task<ExternalServiceResponse> SendAuthenticatorCode(UserLogin user, EnumAuthenticatorType? authenticatorType)
    {
        byte[] secretKey = await _otpAuthenticatorHelper.GenerateSecretKey();
        string authenticatorCode = await _otpAuthenticatorHelper.GetAuthenticatorCode(secretKey);

        var successSms = false;
        var successMail = false;

        if ((authenticatorType & EnumAuthenticatorType.Email) == EnumAuthenticatorType.Email)
        {
            var response = await SendAuthenticatorCodeWithEmail(user, authenticatorCode);
            successMail = response.Success;
        }

        if ((authenticatorType & EnumAuthenticatorType.Sms) == EnumAuthenticatorType.Sms)
        {
            //var response = await SendAuthenticatorCodeWithSms(user, authenticatorCode, secretKey);
            //successSms = response.Success;
        }

        if (successSms && successMail)
            return new ExternalServiceResponse { Success = true, Message = "Verification code sent successfully sms and mail." };
        else if (!successSms && successMail)
            return new ExternalServiceResponse { Success = true, Message = "Verification code sent successfully with mail." };
        else if (successSms && !successMail)
            return new ExternalServiceResponse { Success = true, Message = "Verification code sent successfully with sms." };
        else
            return new ExternalServiceResponse { Success = false, Message = "Verification code could not be sent. Please try again later." };
    }

    public async Task VerifyAuthenticatorCode(UserLogin user, string authenticatorCode, EnumAuthenticatorType? authenticatorType)
    {
        if ((authenticatorType & EnumAuthenticatorType.Email) == EnumAuthenticatorType.Email)
            await VerifyAuthenticatorCodeWithEmail(user, authenticatorCode);
        //if ((authenticatorType & EnumAuthenticatorType.Sms) == EnumAuthenticatorType.Sms)
        //    await VerifyAuthenticatorCodeWithSms(user, authenticatorCode);
    }

    private async Task<SmptMailResponse> SendAuthenticatorCodeWithEmail(UserLogin user, string authenticatorCode)
    {
        authenticatorCode = "1234";
        if (string.IsNullOrEmpty(user.Email))
            return new SmptMailResponse
            {
                Success = false,
                Message = "User Email is empty"
            };

        EmailAuthenticator? emailAuthenticator = await _emailAuthenticatorRepository.GetAsync(predicate: e =>
            e.UserLoginId == user.Id && e.IsVerified == false && e.IsActive == true
        );
        if (emailAuthenticator is null)
        {
            emailAuthenticator =
                new()
                {
                    UserLoginId = user.Id,
                    ActivationKey = authenticatorCode,
                    IsVerified = false,
                    IsActive = true
                };
            await _emailAuthenticatorRepository.AddAsync(emailAuthenticator);
        }
        else
        {
            emailAuthenticator.ActivationKey = authenticatorCode;
            await _emailAuthenticatorRepository.UpdateAsync(emailAuthenticator);
        }

        var toEmailList = new List<ToEmail> { new(email: $"{user.Email}", fullName: $"{user.FirstName} {user.LastName}") };

        var response = await _smtpService.SendEmailAsync(
              new SmtpMail
              {
                  ToList = toEmailList,
                  Subject = "Authenticator Code",
                  TextBody = $"Enter your authenticator code: {authenticatorCode}"
              }
          );
        return response;
    }

    private async Task<ExternalServiceResponse> SendAuthenticatorCodeWithSms(UserLogin user, string authenticatorCode, byte[] secretKey)
    {
        if (string.IsNullOrEmpty(user.GsmNumber))
            return new ExternalServiceResponse
            {
                Success = false,
                Message = "User Phone number is empty"
            };

        OtpAuthenticator? otpAuthenticator = await _otpAuthenticatorRepository.GetAsync(predicate: e =>
            e.UserLoginId == user.Id && e.IsVerified == false && e.IsActive == true
        );
        if (otpAuthenticator is null)
        {
            otpAuthenticator =
               new()
               {
                   UserLoginId = user.Id,
                   SecretKey = secretKey,
                   IsVerified = false,
                   IsActive = true
               };
            otpAuthenticator.AuthenticatorCode = authenticatorCode;
            await _otpAuthenticatorRepository.AddAsync(otpAuthenticator);
        }
        else
        {
            otpAuthenticator.AuthenticatorCode = authenticatorCode;

            await _otpAuthenticatorRepository.UpdateAsync(otpAuthenticator);
        }

        var response = await _smsService.SendSmsAsync(user.GsmNumber!, $"{otpAuthenticator.AuthenticatorCode} is your Merit One Identity verification code");
        return response;
    }

    private async Task VerifyAuthenticatorCodeWithEmail(UserLogin user, string authenticatorCode)
    {
        EmailAuthenticator? emailAuthenticator = await _emailAuthenticatorRepository.GetAsync(predicate: e =>
            e.UserLoginId == user.Id && e.IsVerified == false && e.IsActive == true
        );
        if (emailAuthenticator is null)
            throw new NotFoundException("Email Authenticator not found.");
        if (emailAuthenticator.ActivationKey != authenticatorCode)
            throw new BusinessException("Authenticator code is invalid.");
        emailAuthenticator.IsVerified = true;
        emailAuthenticator.IsActive = false;
        await _emailAuthenticatorRepository.UpdateAsync(emailAuthenticator);
    }

    private async Task VerifyAuthenticatorCodeWithSms(UserLogin user, string authenticatorCode)
    {
        OtpAuthenticator? otpAuthenticator = await _otpAuthenticatorRepository.GetAsync(predicate: e => e.UserLoginId == user.Id && e.IsVerified == false);
        if (otpAuthenticator is null)
            throw new NotFoundException("Otp Authenticator not found.");

        if (otpAuthenticator.AuthenticatorCode != authenticatorCode)
            throw new BusinessException("Otp Authenticator code is invalid.");

        otpAuthenticator.IsVerified = true;
        otpAuthenticator.IsActive = false;
        await _otpAuthenticatorRepository.UpdateAsync(otpAuthenticator);

    }
}
