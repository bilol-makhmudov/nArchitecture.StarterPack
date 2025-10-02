using System.ComponentModel;

namespace ArchForge.Core.Security.Enums;
public enum EnumAuthProvider : byte
{
    [Description("Local")]
    Local = 0,

    [Description("Google")]
    Google = 1,

    [Description("Facebook")]
    Facebook = 2,
   
}

