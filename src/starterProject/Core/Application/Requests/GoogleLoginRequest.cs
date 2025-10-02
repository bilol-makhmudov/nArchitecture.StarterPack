namespace ArchForge.Core.Application.Requests;
public class GoogleLoginRequest
{
    public int ApplicationId { get; set; }
    public int LoginGroupId { get; set; }
    public string Credential { get; set; } = string.Empty;
}
