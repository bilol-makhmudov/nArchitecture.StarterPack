namespace ArchForge.Core.Application.Pipelines.Authorization;
public interface ISecuredRequest
{
    public string[] AppPermissions { get; }
}

