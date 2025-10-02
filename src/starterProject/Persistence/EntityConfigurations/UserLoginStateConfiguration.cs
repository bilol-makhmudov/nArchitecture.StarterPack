using ArchForge.Core.Security.Enums;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;
public class UserLoginStateConfiguration : IEntityTypeConfiguration<UserLoginState>
{
    public const string TableName = "UserLoginStates";
    public const string TableSchemaName = "Security";
    public const string TableFullName = "Security.UserLoginStates";
    public void Configure(EntityTypeBuilder<UserLoginState> builder)
    {
        builder.ToTable(TableName, TableSchemaName).HasKey(uls => uls.Id);
        builder.Property(uls => uls.Id).HasColumnName("UserLoginStateId").ValueGeneratedNever();
        builder.Property(uls => uls.Name).HasColumnName("Name").HasMaxLength(50).IsRequired();
        builder.HasIndex(uls => uls.Name).IsUnique().HasFilter("IsDeleted = 0");
        builder.Property(uls => uls.Description).HasColumnName("Description").HasMaxLength(255).IsRequired();
        builder.Property(uls => uls.SortOrder).HasColumnName("SortOrder").IsRequired().HasDefaultValue(0);
        builder.Property(uls => uls.ModifiedBy).IsRequired(false);
        builder.Property(uls => uls.ModifiedDate).HasColumnName("ModifiedDate").HasColumnType("smalldatetime").HasDefaultValueSql("GETDATE()").IsRequired();
        builder.Property(uls => uls.IsActive).HasColumnName("IsActive").IsRequired(false).HasDefaultValueSql("1");
        builder.Property(uls => uls.IsDeleted).HasColumnName("IsDeleted").IsRequired(false).HasDefaultValueSql("0");

        builder.HasQueryFilter(uls => uls.IsDeleted == false);

        builder.HasOne(cr => cr.ModifiedUser).WithMany().HasForeignKey(cr => cr.ModifiedBy).IsRequired(false).OnDelete(DeleteBehavior.NoAction);

        builder.HasData(_seeds);
    }
    private IEnumerable<UserLoginState> _seeds
    {
        get
        {
            IEnumerable<UserLoginState> states = getFeatureUserLoginStates();
            foreach (UserLoginState state in states)
                yield return state;
        }
    }

    private IEnumerable<UserLoginState> getFeatureUserLoginStates()
    {
        List<UserLoginState> featureUserLoginStates =
        [
                new() { Id = (byte)EnumUserLoginState.Active, Name = "Active", Description = "Aktif", SortOrder = 10 },
                new() { Id = (byte)EnumUserLoginState.PasswordChange, Name = "PasswordChange", Description = "Sifre Degistirme", SortOrder = 20 },
                new() { Id = (byte)EnumUserLoginState.AwaitingApproval, Name = "AwaitingApproval", Description = "Onay Bekliyor", SortOrder = 30 },
                new() { Id = (byte)EnumUserLoginState.Locked, Name = "Locked", Description = "Kilitlendi", SortOrder = 40 },
        ];

        return featureUserLoginStates;
    }
}
