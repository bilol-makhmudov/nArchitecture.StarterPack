using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;
public class LoginGroupConfiguration : IEntityTypeConfiguration<LoginGroup>
{
    public const string TableName = "LoginGroups";
    public const string TableSchemaName = "Security";
    public const string TableFullName = "Security.LoginGroups";
    public void Configure(EntityTypeBuilder<LoginGroup> builder)
    {
        builder.ToTable(TableName, TableSchemaName).HasKey(lg => lg.Id);

        builder.Property(lg => lg.Id).HasColumnName("LoginGroupId").UseIdentityColumn();
        builder.Property(lg => lg.Name).HasColumnName("Name").HasMaxLength(50).IsRequired();
        builder.Property(lg => lg.NameCode).HasColumnName("NameCode").HasMaxLength(50).IsRequired();
        builder.HasIndex(lg => lg.NameCode).IsUnique().HasFilter("IsDeleted = 0");
        builder.Property(lg => lg.Description).HasColumnName("Description").HasMaxLength(255);
        builder.Property(lg => lg.LogOutTimeParameter).HasColumnName("LogOutTimeParameter");
        builder.Property(lg => lg.ModifiedBy).IsRequired(false);
        builder.Property(lg => lg.ModifiedDate).HasColumnName("ModifiedDate").HasColumnType("smalldatetime").HasDefaultValueSql("GETDATE()").IsRequired();
        builder.Property(lg => lg.IsActive).HasColumnName("IsActive").IsRequired(false).HasDefaultValueSql("1");
        builder.Property(lg => lg.IsDeleted).HasColumnName("IsDeleted").IsRequired(false).HasDefaultValueSql("0");

        builder.HasQueryFilter(lg => lg.IsDeleted == false);

        builder.HasOne(sr => sr.ModifiedUser).WithMany().HasForeignKey(cr => cr.ModifiedBy).IsRequired(false).OnDelete(DeleteBehavior.SetNull);
        builder.HasMany(lg => lg.LoginGroupAppPermissions);


        builder.HasData(_seeds);

        builder.HasBaseType((string)null!);
    }

    public static int SystemGodId { get; } = 1;
    public static int BranchAdminId { get; } = 2;


    private IEnumerable<LoginGroup> _seeds
    {
        get
        {

            yield return new()
            {
                Id = SystemGodId,
                Name = "SystemGod",
                Description = "Full Access All of the InterLimousine",
                LogOutTimeParameter = 86400
            };

            yield return new()
            {
                Id = BranchAdminId,
                Name = "BranchAdmin",
                Description = "Admin Access of the Branch",
                LogOutTimeParameter = 86400
            };
        }
    }
}
