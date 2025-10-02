using System.Net.Mail;
using System.Net;
using Azure;


namespace ArchForge.Core.Mailing;
public class SmtpManager : ISmtpService
{
    private readonly SmtpSettings _smtpSettings;

    public SmtpManager(SmtpSettings configuration)
    {
        _smtpSettings = configuration;
    }

    public void SendMail(SmtpMail mail)
    {
        if (mail.ToList == null || mail.ToList.Count < 1)
            return;

        using var smtp = new SmtpClient(_smtpSettings.Server, _smtpSettings.Port)
        {
            Credentials = _smtpSettings.AuthenticationRequired
                ? new NetworkCredential(_smtpSettings.UserName, _smtpSettings.Password)
                : null
        };

        using var message = CreateMailMessage(mail);
        smtp.Send(message);
    }

    public async Task<SmptMailResponse> SendEmailAsync(SmtpMail mail)
    {
        var response = new SmptMailResponse();
        // Alici listesi kontrolü
        if (mail.ToList == null || !mail.ToList.Any()) // .Any() daha modern ve null check sonrasi daha güvenli
        {
            response.Success = false;
            response.Message = "'ToList' ögesi bos olamaz veya alici içermelidir.";
            return response;
        }

        using var smtp = new SmtpClient(_smtpSettings.Server, _smtpSettings.Port)
        {
            Credentials = _smtpSettings.AuthenticationRequired
                ? new NetworkCredential(_smtpSettings.UserName, _smtpSettings.Password)
                : null,
            EnableSsl = false, // BURASI ÇOK ÖNEMLI: SSL/TLS'yi etkinlestir
            DeliveryMethod = SmtpDeliveryMethod.Network, // Genellikle bu ayari belirtmek iyi bir pratik
            UseDefaultCredentials = false // Genellikle kimlik dogrulama gerekiyorsa false yapilir
        };

        using var message = CreateMailMessage(mail); // Metot adlandirmasi PascalCase olmali

        try
        {
            await smtp.SendMailAsync(message);
            response.Success = true;
            response.Message = "E-posta basariyla gönderilmistir.";
        }
        catch (SmtpFailedRecipientsException ex) // Daha spesifik hata yakalama
        {
            response.Success = false;
            response.Message = $"E-posta bazi alicilara gönderilemedi. Detay: {ex.InnerExceptions.FirstOrDefault()?.Message ?? ex.Message}";
        }
        catch (SmtpFailedRecipientException ex) // Tek bir aliciya gönderilememe
        {
            response.Success = false;
            response.Message = $"E-posta '{ex.FailedRecipient}' adresine gönderilemedi. Detay: {ex.Message}";
        }
        catch (SmtpException ex) // SMTP sunucusuyla ilgili genel hatalar
        {
            response.Success = false;
            response.Message = $"SMTP sunucusuyla ilgili bir hata olustu: {ex.Message}";
        }
        catch (Exception ex) // Diger tüm beklenmedik hatalar
        {
            response.Success = false;
            response.Message = $"E-posta gönderilirken beklenmeyen bir hata olustu: {ex.Message}";
        }

        return response;
    }

    private MailMessage CreateMailMessage(SmtpMail mail)
    {
        var mailMessage = new MailMessage
        {
            From = new MailAddress(_smtpSettings.SenderEmail, _smtpSettings.SenderFullName),
            Subject = mail.Subject,
            Body = !string.IsNullOrWhiteSpace(mail.HtmlBody) ? mail.HtmlBody : mail.TextBody,
            IsBodyHtml = !string.IsNullOrWhiteSpace(mail.HtmlBody),
        };

        // To - CC - BCC
        foreach (var to in mail.ToList)
            mailMessage.To.Add(new MailAddress(to.Email, to.FullName));

        if (mail.CcList != null)
            foreach (var cc in mail.CcList)
                mailMessage.CC.Add(new MailAddress(cc.Email, cc.FullName));

        if (mail.BccList != null)
            foreach (var bcc in mail.BccList)
                mailMessage.Bcc.Add(new MailAddress(bcc.Email, bcc.FullName));

        if (mail.Attachments != null)
            foreach (var attachment in mail.Attachments)
            {
                using var attachmentStream = new MemoryStream(attachment.Content);
                var mailAttachment = new System.Net.Mail.Attachment(attachmentStream, attachment.FileName, attachment.ContentType);
                mailMessage.Attachments.Add(mailAttachment);
            }

        return mailMessage;
    }
}
