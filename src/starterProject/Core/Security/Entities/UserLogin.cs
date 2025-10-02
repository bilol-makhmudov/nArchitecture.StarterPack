using ArchForge.Core.Persistence.Repositories;
using ArchForge.Core.Security.Enums;

namespace ArchForge.Core.Security.Entities;
public class UserLogin<TId> : Entity<TId>
{
    public byte AuthProviderId { get; set; }
    public byte StateId { get; set; }
    public byte BranchId { get; set; }
    public int BranchAccess { get; set; }
    public string? UserName { get; set; }
    public string Email { get; set; }
    public string? GsmNumber { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public byte[] PasswordSalt { get; set; }
    public byte[] PasswordHash { get; set; }
    public byte? AccessFailedCount { get; set; }
    public DateTime? LockoutEndDate { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public UserLogin()
    {
        Email = string.Empty;
        PasswordHash = Array.Empty<byte>();
        PasswordSalt = Array.Empty<byte>();
        FirstName = string.Empty;
        LastName = string.Empty;
        StateId = (byte)EnumUserLoginState.PasswordChange;
        AuthProviderId= (byte)EnumAuthProvider.Local;
    }

    public UserLogin(string email, string firstName, string lastName, byte[] passwordSalt, byte[] passwordHash, byte stateId, byte authProviderId)
    {
        Email = email;
        PasswordSalt = passwordSalt;
        PasswordHash = passwordHash;
        FirstName = firstName;
        LastName = lastName;
        StateId = stateId;
        AuthProviderId = authProviderId;
    }

    public UserLogin(TId id, string email, string firstName, string lastName, byte[] passwordSalt, byte[] passwordHash, byte stateId, byte authProviderId) : base(id)
    {
        Email = email;
        PasswordSalt = passwordSalt;
        PasswordHash = passwordHash;
        FirstName = firstName;
        LastName = lastName;
        StateId = stateId;
        AuthProviderId = authProviderId;
    }
}

