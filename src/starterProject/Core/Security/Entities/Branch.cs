using ArchForge.Core.Application.Helpers;
using ArchForge.Core.Persistence.Repositories;

namespace ArchForge.Core.Security.Entities;
public class Branch<TId> : Entity<TId>
{
    public int BranchEnum { get; set; }
    public byte SortOrder { get; set; }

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
    public string Code { get; set; } = string.Empty;
}
