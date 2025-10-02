using ArchForge.Core.Persistence.Repositories;

namespace ArchForge.Core.Security.Entities;
public class UserLoginGroup<TId, TUserLoginId, TLoginGroupId> : Entity<TId>
{
    public TUserLoginId UserLoginId { get; set; }
    public TLoginGroupId LoginGroupId { get; set; }

    public UserLoginGroup()
    {
        UserLoginId = default!;
        LoginGroupId = default!;
    }

    public UserLoginGroup(TUserLoginId userLoginId, TLoginGroupId loginGroupId)
    {
        UserLoginId = userLoginId;
        LoginGroupId = loginGroupId;
    }

    public UserLoginGroup(TId id, TUserLoginId userLoginId, TLoginGroupId loginGroupId) : base(id)
    {
        UserLoginId = userLoginId;
        LoginGroupId = loginGroupId;
    }
}
