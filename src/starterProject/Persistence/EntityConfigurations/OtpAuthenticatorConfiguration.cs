using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class OtpAuthenticatorConfiguration : IEntityTypeConfiguration<OtpAuthenticator>
{
    public const string TableName = "OtpAuthenticators";
    public const string TableSchemaName = "Security";
    public const string TableFullName = "Security.OtpAuthenticators";
    public void Configure(EntityTypeBuilder<OtpAuthenticator> builder)
    {
        builder.ToTable(TableName, TableSchemaName).HasKey(oa => oa.Id);

        builder.Property(oa => oa.Id).HasColumnName("OtpAuthenticatorId").UseIdentityColumn();
        builder.Property(oa => oa.UserLoginId).HasColumnName("UserLoginId").IsRequired();
        builder.Property(oa => oa.SecretKey).HasColumnName("SecretKey").IsRequired();
        builder.Property(oa => oa.IsVerified).HasColumnName("IsVerified").IsRequired();
        builder.Property(oa => oa.ModifiedBy).IsRequired(false);
        builder.Property(oa => oa.ModifiedDate).HasColumnName("ModifiedDate").HasColumnType("smalldatetime").HasDefaultValueSql("GETDATE()").IsRequired();
        builder.Property(oa => oa.IsActive).HasColumnName("IsActive").IsRequired(false).HasDefaultValueSql("1");
        builder.Property(oa => oa.IsDeleted).HasColumnName("IsDeleted").IsRequired(false).HasDefaultValueSql("0");

        builder.HasQueryFilter(oa => oa.IsDeleted == false);

        builder.HasOne(sr => sr.ModifiedUser).WithMany().HasForeignKey(cr => cr.ModifiedBy).IsRequired(false).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(oa => oa.UserLogin).WithMany(wm => wm.OtpAuthenticators).HasForeignKey(fk => fk.UserLoginId);

        builder.HasBaseType((string)null!);
    }
}
