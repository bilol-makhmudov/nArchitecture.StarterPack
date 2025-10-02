using ArchForge.Core.Application.Helpers;
using ArchForge.Core.Persistence.Repositories;

namespace ArchForge.Core.Security.Entities;
public class LoginGroup<TId> : Entity<TId>
{
    public string NameCode { get; private set; } = string.Empty;
    private string _name = string.Empty;

    public string Name
    {
        get => _name;
        init
        {
            _name = value;
            NameCode = StringHelper.TurkishCharacterToEnglishToUpper(value);
        }
    }
    public string Description { get; set; }
    public int? LogOutTimeParameter { get; set; }

    public LoginGroup()
    {
        Name = string.Empty;
        Description = string.Empty;
    }

    public LoginGroup(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public LoginGroup(TId id, string name, string description) : base(id)
    {
        Name = name;
        Description = description;
    }
}
