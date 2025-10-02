using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public const string TableName = "RefreshTokens";
    public const string TableSchemaName = "Security";
    public const string TableFullName = "Security.RefreshTokens";
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable(TableName, TableSchemaName).HasKey(rt => rt.Id);

        builder.Property(rt => rt.Id).HasColumnName("RefreshTokenId").UseIdentityColumn();
        builder.Property(rt => rt.UserLoginId).HasColumnName("UserLoginId").IsRequired();
        builder.Property(rt => rt.ApplicationId).HasColumnName("ApplicationId").IsRequired();
        builder.Property(rt => rt.Token).HasColumnName("Token").IsRequired();
        builder.Property(rt => rt.ExpirationDate).HasColumnName("ExpiresDate").IsRequired();
        builder.Property(rt => rt.CreatedByIp).HasColumnName("CreatedByIp").IsRequired();
        builder.Property(rt => rt.RevokedDate).HasColumnName("RevokedDate");
        builder.Property(rt => rt.RevokedByIp).HasColumnName("RevokedByIp");
        builder.Property(rt => rt.ReplacedByToken).HasColumnName("ReplacedByToken");
        builder.Property(rt => rt.ReasonRevoked).HasColumnName("ReasonRevoked");
        builder.Property(rt => rt.ModifiedBy).IsRequired(false);
        builder.Property(rt => rt.ModifiedDate).HasColumnName("ModifiedDate").HasColumnType("smalldatetime").HasDefaultValueSql("GETDATE()").IsRequired();
        builder.Property(rt => rt.IsActive).HasColumnName("IsActive").IsRequired(false).HasDefaultValueSql("1");
        builder.Property(rt => rt.IsDeleted).HasColumnName("IsDeleted").IsRequired(false).HasDefaultValueSql("0");

        builder.HasQueryFilter(rt => rt.IsDeleted == false);

        builder.HasOne(cr => cr.ModifiedUser).WithMany().HasForeignKey(cr => cr.ModifiedBy).IsRequired(false).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(rt => rt.UserLogin).WithMany(wm => wm.RefreshTokens).HasForeignKey(fk => fk.UserLoginId);
        builder.HasOne(rt => rt.AppPermission).WithMany(wm => wm.RefreshTokens).HasForeignKey(fk => fk.ApplicationId);


        builder.HasBaseType((string)null!);
    }
}
