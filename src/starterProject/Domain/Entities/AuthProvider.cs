using ArchForge.Core.Persistence.Repositories;

namespace Domain.Entities;
public class AuthProvider : Entity<byte>
{
    public string Name { get; set; }
    public string Description { get; set; }
    public byte SortOrder { get; set; }

    public virtual ICollection<UserLogin> UserLogins { get; set; } = default!;

    public AuthProvider()
    {
        Name = string.Empty;
        Description = string.Empty;
        SortOrder = 0;
    }

    public AuthProvider(string name, string description, byte sortOrder)
    {
        Name = name;
        Description = description;
        SortOrder = sortOrder;
    }

    public AuthProvider(byte id, string name, string description, byte sortOrder) : base(id)
    {
        Name = name;
        Description = description;
        SortOrder = sortOrder;
    }
}
