using ArchForge.Core.Security.Enums;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class UserLoginConfiguration : IEntityTypeConfiguration<UserLogin>
{
    public const string TableName = "UserLogins";
    public const string TableSchemaName = "Security";
    public const string TableFullName = "Security.UserLogins";
    public void Configure(EntityTypeBuilder<UserLogin> builder)
    {
        builder.ToTable(TableName, TableSchemaName).HasKey(u => u.Id);

        builder.Property(u => u.Id).HasColumnName("UserLoginId").UseIdentityColumn();
        builder.Property(u => u.AuthProviderId).HasColumnName("AuthProviderId").IsRequired();
        builder.Property(u => u.StateId).HasColumnName("StateId");
        builder.Property(u => u.BranchId).HasColumnName("BranchId").IsRequired();
        builder.Property(u => u.BranchAccess).HasColumnName("BranchAccess").IsRequired();
        builder.Property(u => u.UserName).HasColumnName("UserName").HasMaxLength(20);
        builder.Property(u => u.Email).HasColumnName("Email").HasMaxLength(100).IsRequired();
        builder.Property(u => u.GsmNumber).HasColumnName("GsmNumber").HasMaxLength(50);
        builder.Property(u => u.FirstName).HasColumnName("FirstName").HasMaxLength(100);
        builder.Property(u => u.LastName).HasColumnName("LastName").HasMaxLength(100);
        builder.Property(u => u.PasswordSalt).HasColumnName("PasswordSalt").IsRequired();
        builder.Property(u => u.PasswordHash).HasColumnName("PasswordHash").IsRequired();
        builder.Property(u => u.AccessFailedCount).HasColumnName("AccessFailedCount");
        builder.Property(u => u.LockoutEndDate).HasColumnName("LockoutEndDate").HasColumnType("smalldatetime");
        builder.Property(u => u.RowVersion).HasColumnName("RowVersion").IsRowVersion();
        builder.Property(u => u.ModifiedBy).IsRequired(false);
        builder.Property(u => u.ModifiedDate).HasColumnName("ModifiedDate").HasColumnType("smalldatetime").HasDefaultValueSql("GETDATE()").IsRequired();
        builder.Property(u => u.IsActive).HasColumnName("IsActive").IsRequired(false).HasDefaultValueSql("1");
        builder.Property(u => u.IsDeleted).HasColumnName("IsDeleted").IsRequired(false).HasDefaultValueSql("0");

        builder.HasQueryFilter(u => u.IsDeleted == false);

        builder.HasOne(t => t.Branch).WithMany().HasForeignKey(t => t.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(cr => cr.ModifiedUser).WithMany().HasForeignKey(cr => cr.ModifiedBy).IsRequired(false).OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(u => u.UserLoginState).WithMany(wm => wm.UserLogins).HasForeignKey(fk => fk.StateId);
        builder.HasOne(u => u.AuthProvider).WithMany(wm => wm.UserLogins).HasForeignKey(fk => fk.AuthProviderId);


        builder.HasMany(u => u.UserLoginGroups);
        builder.HasMany(u => u.RefreshTokens);
        builder.HasMany(u => u.EmailAuthenticators);
        builder.HasMany(u => u.OtpAuthenticators);


        builder.HasData(_seeds);

        builder.HasBaseType((string)null!);
    }

    public static readonly long SystemGodId = 1;

    private IEnumerable<UserLogin> _seeds
    {
        get
        {
            UserLogin systemGod =
                new()
                {
                    Id = SystemGodId,
                    UserName = "Admin",
                    Email = "tunay.aydogan@meritnet.com",
                    FirstName = "System",
                    LastName = "God",
                    PasswordHash = [70, 6, 13, 246, 172, 168, 15, 241, 96, 194, 90, 255, 49, 201, 124, 227, 243, 54, 173, 72, 95, 157, 255, 111, 118, 42, 77, 49, 189, 39, 53, 99, 5, 106, 122, 205, 190, 14, 98, 204, 249, 171, 41, 179, 27, 171, 225, 69, 254, 237, 212, 157, 88, 191, 186, 182, 142, 141, 119, 152, 37, 31, 0, 65],
                    PasswordSalt = [11, 38, 169, 180, 248, 236, 90, 222, 151, 17, 201, 134, 119, 248, 101, 100, 206, 49, 93, 236, 87, 165, 75, 206, 247, 162, 2, 214, 121, 18, 24, 116, 105, 243, 232, 20, 139, 250, 64, 14, 173, 139, 56, 17, 167, 103, 186, 75, 18, 80, 224, 56, 251, 198, 52, 22, 24, 122, 66, 163, 16, 52, 12, 138, 143, 158, 130, 135, 60, 65, 30, 93, 21, 46, 176, 99, 169, 113, 80, 156, 178, 57, 200, 95, 229, 41, 135, 9, 125, 123, 26, 187, 63, 146, 252, 19, 202, 255, 68, 127, 123, 98, 192, 230, 133, 147, 242, 89, 23, 158, 242, 199, 157, 59, 213, 132, 119, 97, 29, 68, 91, 76, 28, 20, 184, 68, 230, 68],
                    GsmNumber = "+905480000000",
                    StateId = (byte)EnumUserLoginState.Active,
                    AuthProviderId = (byte)EnumAuthProvider.Local,
                    BranchId = 1,
                    BranchAccess = (int)(EnumBranch.Branch1 | EnumBranch.Branch2 | EnumBranch.Branch3)
                };

            yield return systemGod;
        }
    }
}
