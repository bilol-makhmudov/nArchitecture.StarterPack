using Application.Helpers.Models;
using System.Text;
using System.Xml;

namespace Application.Services.SmsService;
public class SmsManager : ISmsService
{
    private const string apiUrl = "https://gw.maradit.net";
    private const string _sellerId = "100"; // Seller id: in most case it is 100.
    private const string _username = "mercure";
    private const string _password = "M34p2.1!";
    private string SDate => DateTime.Now.ToString("ddMMyyyyHHmm");
    private string EDate => DateTime.Now.AddDays(1).ToString("ddMMyyyyHHmm");


    public SmsManager()
    {
    }

    public async Task<ExternalServiceResponse> SendSmsAsync(string number, string message)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Encoding = Encoding.Unicode;

            settings.Indent = true;
            settings.IndentChars = ("    ");

            using (XmlWriter writer = XmlWriter.Create(sb, settings))
            {
                writer.WriteProcessingInstruction("xml", "version=\"1.0\" encoding=\"UTF-8\"");
                writer.WriteStartElement("MainmsgBody");
                writer.WriteElementString("Command", "0");
                writer.WriteElementString("PlatformID", "1");
                writer.WriteElementString("UserName", _username);
                writer.WriteElementString("PassWord", _password);
                writer.WriteElementString("ChannelCode", _sellerId);
                writer.WriteElementString("Mesgbody", message);
                writer.WriteElementString("Numbers", number); // 905001112233,905001112234,905001112235,...
                writer.WriteElementString("Type", "1");
                writer.WriteElementString("Originator", "");
                writer.WriteElementString("SDate", SDate); // ddMMyyyyHHmm
                writer.WriteElementString("EDate", EDate);

                writer.WriteEndElement(); // MainmsgBody
                writer.Flush();
            }
            using (var httpClient = new HttpClient { Timeout = TimeSpan.FromMinutes(5) })
            {
                var content = new StringContent(sb.ToString(), Encoding.UTF8, "application/x-www-form-urlencoded");

                var responseHttp = await httpClient.PostAsync(apiUrl, content);

                var responseContent = await responseHttp.Content.ReadAsStringAsync();

                var response = new ExternalServiceResponse
                {
                    Success = responseHttp.IsSuccessStatusCode && responseContent.Contains("ID:"),
                    Message = responseContent
                };
                return response;
            }

        }
        catch (Exception ex)
        {
            var response = new ExternalServiceResponse
            {
                Success = false,
                Message = ex.Message
            };
            return response;
        }
    }
}

