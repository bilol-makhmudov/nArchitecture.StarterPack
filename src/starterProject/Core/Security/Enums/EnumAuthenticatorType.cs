namespace ArchForge.Core.Security.Enums;

[Flags]
public enum EnumAuthenticatorType : byte
{
    None = 0,
    Email = 1,
    Sms = 2
}
