using System.ComponentModel;

namespace ArchForge.Core.Security.Enums;
public enum EnumUserLoginState : byte
{
    [Description("Active")]
    Active = 0,

    [Description("Password Change")]
    PasswordChange = 1,

    [Description("Awaiting Approval")]
    AwaitingApproval = 2,

    [Description("Locked")]
    Locked = 3,

}
