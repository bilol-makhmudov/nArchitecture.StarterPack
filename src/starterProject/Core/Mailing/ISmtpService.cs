namespace ArchForge.Core.Mailing;
public interface ISmtpService
{
    Task<SmptMailResponse> SendEmailAsync(SmtpMail mail);
}

