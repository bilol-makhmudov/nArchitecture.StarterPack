using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArchForge.Core.Mailing;
public class SmtpMail
{
    public string Subject { get; set; }
    public string TextBody { get; set; }
    public string HtmlBody { get; set; }
    public List<ToEmail> ToList { get; set; }
    public List<Attachment>? Attachments { get; set; }
    public List<ToEmail>? CcList { get; set; }
    public List<ToEmail>? BccList { get; set; }
    public string? UnsubscribeLink { get; set; }

    public SmtpMail()
    {
        Subject = string.Empty;
        TextBody = string.Empty;
        HtmlBody = string.Empty;
        ToList = [];
    }

    public SmtpMail(string subject, string textBody, string htmlBody, List<ToEmail> toList)
    {
        Subject = subject;
        TextBody = textBody;
        HtmlBody = htmlBody;
        ToList = toList;
    }
}
