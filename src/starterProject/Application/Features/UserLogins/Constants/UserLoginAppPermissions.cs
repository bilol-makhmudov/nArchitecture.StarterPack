namespace Application.Features.UserLogins.Constants;

public static class UserLoginAppPermissions
{
    private const string _section = "UserLogins";

    public const string List = $"{_section}.List";
    public const string Create = $"{_section}.Create";
    public const string Read = $"{_section}.Read";
    public const string Invite = $"{_section}.Invite";
    public const string Update = $"{_section}.Update";
    public const string Delete = $"{_section}.Delete";
}
