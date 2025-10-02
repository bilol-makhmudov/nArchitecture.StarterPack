using ArchForge.Core.Persistence.Repositories;

namespace Domain.Entities;
public class UserLoginState : Entity<byte>
{
    public string Name { get; set; }
    public string Description { get; set; }
    public byte SortOrder { get; set; }

    public virtual UserLogin? ModifiedUser { get; set; } = default!;
    public virtual ICollection<UserLogin> UserLogins { get; set; } = new HashSet<UserLogin>();

    public UserLoginState()
    {
        Name = string.Empty;
        Description = string.Empty;
        SortOrder = 0;
    }

    public UserLoginState(string name, string description, byte sortOrder)
    {
        Name = name;
        Description = description;
        SortOrder = sortOrder;
    }

    public UserLoginState(byte id, string name, string description, byte sortOrder) : base(id)
    {
        Name = name;
        Description = description;
        SortOrder = sortOrder;
    }
}

