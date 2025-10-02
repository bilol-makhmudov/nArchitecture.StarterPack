using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class UserLoginGroupConfiguration : IEntityTypeConfiguration<UserLoginGroup>
{
    public const string TableName = "UserLoginGroups";
    public const string TableSchemaName = "Security";
    public const string TableFullName = "Security.UserLoginGroups";
    public void Configure(EntityTypeBuilder<UserLoginGroup> builder)
    {
        builder.ToTable(TableName, TableSchemaName).HasKey(ulg => ulg.Id);

        builder.Property(ulg => ulg.Id).HasColumnName("UserLoginGroupId").UseIdentityColumn();
        builder.Property(ulg => ulg.UserLoginId).HasColumnName("UserLoginId").IsRequired();
        builder.Property(ulg => ulg.LoginGroupId).HasColumnName("LoginGroupId").IsRequired();
        builder.Property(ulg => ulg.ModifiedBy).IsRequired(false);
        builder.Property(ulg => ulg.ModifiedDate).HasColumnName("ModifiedDate").HasColumnType("smalldatetime").HasDefaultValueSql("GETDATE()").IsRequired();
        builder.Property(ulg => ulg.IsActive).HasColumnName("IsActive").IsRequired(false).HasDefaultValueSql("1");
        builder.Property(ulg => ulg.IsDeleted).HasColumnName("IsDeleted").IsRequired(false).HasDefaultValueSql("0");

        builder.HasQueryFilter(ulg => ulg.IsDeleted == false);

        builder.HasOne(cr => cr.ModifiedUser).WithMany().HasForeignKey(cr => cr.ModifiedBy).IsRequired(false).OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(ulg => ulg.UserLogin).WithMany(wm => wm.UserLoginGroups).HasForeignKey(fk => fk.UserLoginId);
        builder.HasOne(ulg => ulg.LoginGroup);

        builder.HasData(_seeds);

        builder.HasBaseType((string)null!);
    }

    private IEnumerable<UserLoginGroup> _seeds
    {
        get
        {
            yield return new()
            {
                Id = 1,
                UserLoginId = UserLoginConfiguration.SystemGodId,
                LoginGroupId = LoginGroupConfiguration.SystemGodId,
            };
        }
    }
}
