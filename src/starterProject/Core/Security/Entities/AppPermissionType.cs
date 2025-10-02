using ArchForge.Core.Persistence.Repositories;

namespace ArchForge.Core.Security.Entities;
public class AppPermissionType<TId> : Entity<TId>
{
    public string Name { get; set; }

    public AppPermissionType()
    {
        Name = string.Empty;
    }

    public AppPermissionType(string name)
    {
        Name = name;
    }

    public AppPermissionType(TId id, string name) : base(id)
    {
        Name = name;
    }
}
