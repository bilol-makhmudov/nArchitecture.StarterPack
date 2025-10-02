using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class EmailAuthenticatorConfiguration : IEntityTypeConfiguration<EmailAuthenticator>
{
    public const string TableName = "EmailAuthenticators";
    public const string TableSchemaName = "Security";
    public const string TableFullName = "Security.EmailAuthenticators";
    public void Configure(EntityTypeBuilder<EmailAuthenticator> builder)
    {
        builder.ToTable(TableName, TableSchemaName).HasKey(ea => ea.Id);

        builder.Property(ea => ea.Id).HasColumnName("EmailAuthenticatorId").UseIdentityColumn();
        builder.Property(ea => ea.UserLoginId).HasColumnName("UserLoginId").IsRequired();
        builder.Property(ea => ea.ActivationKey).HasColumnName("ActivationKey");
        builder.Property(ea => ea.IsVerified).HasColumnName("IsVerified").IsRequired();
        builder.Property(ea => ea.ModifiedBy).IsRequired(false);
        builder.Property(ea => ea.ModifiedDate).HasColumnName("ModifiedDate").HasColumnType("smalldatetime").HasDefaultValueSql("GETDATE()").IsRequired();
        builder.Property(ea => ea.IsActive).HasColumnName("IsActive").IsRequired(false).HasDefaultValueSql("1");
        builder.Property(ea => ea.IsDeleted).HasColumnName("IsDeleted").IsRequired(false).HasDefaultValueSql("0");

        builder.HasQueryFilter(ea => ea.IsDeleted == false);

        builder.HasOne(a => a.ModifiedUser).WithMany().HasForeignKey(cr => cr.ModifiedBy).IsRequired(false).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(ea => ea.UserLogin).WithMany(wm => wm.EmailAuthenticators).HasForeignKey(fk => fk.UserLoginId);

        builder.HasBaseType((string)null!);
    }
}
