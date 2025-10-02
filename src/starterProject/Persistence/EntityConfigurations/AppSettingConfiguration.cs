using ArchForge.Core.Security.Enums;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;
public class AppSettingConfiguration : IEntityTypeConfiguration<AppSetting>
{
    public const string TableName = "AppSettings";
    public const string TableSchemaName = "Configurations";
    public const string TableFullName = "Configurations.AppSettings";
    public void Configure(EntityTypeBuilder<AppSetting> builder)
    {
        builder.ToTable(TableName, TableSchemaName).HasKey(apt => apt.Id);
        builder.Property(aps => aps.Id).HasColumnName("AppSettingId").UseIdentityColumn();
        builder.Property(aps => aps.ApplicationId).HasColumnName("ApplicationId").IsRequired();
        builder.Property(aps => aps.EncryptedAppId).HasColumnName("EncryptedAppId").IsRequired();
        builder.Property(aps => aps.ApplicationName).HasColumnName("ApplicationName").HasMaxLength(250).IsRequired();
        builder.Property(aps => aps.RedirectUrl).HasColumnName("RedirectUrl").HasMaxLength(250).IsRequired();
        builder.Property(aps => aps.AuthenticatorTypeEnum).HasColumnName("AuthenticatorTypeEnum").IsRequired();
        builder.Property(aps => aps.AccessTokenExpirationTime).HasColumnName("AccessTokenExpirationTime").IsRequired();
        builder.Property(aps => aps.ModifiedBy).IsRequired(false);
        builder.Property(aps => aps.ModifiedDate).HasColumnName("ModifiedDate").HasColumnType("smalldatetime").HasDefaultValueSql("GETDATE()").IsRequired();
        builder.Property(aps => aps.IsActive).HasColumnName("IsActive").IsRequired(false).HasDefaultValueSql("1");
        builder.Property(aps => aps.IsDeleted).HasColumnName("IsDeleted").IsRequired(false).HasDefaultValueSql("0");

        builder.HasQueryFilter(aps => aps.IsDeleted == false);

        builder.HasOne(aps => aps.ModifiedUser).WithMany().HasForeignKey(cr => cr.ModifiedBy).IsRequired(false).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(aps => aps.AppPermission).WithOne(wm => wm.AppSetting).HasForeignKey<AppSetting>(fk => fk.ApplicationId);

        builder.HasData(_seeds);

        builder.HasBaseType((string)null!);
    }

    private IEnumerable<AppSetting> _seeds
    {
        get
        {

            yield return new()
            {
                Id = 1,
                ApplicationId = AppPermissionConfiguration.MainApplicationId,
                ApplicationName = "InterLimousine",
                EncryptedAppId= "kvj8LzpFwarW2sy95UWhgCkT5VPefokpYWruIZlQ6E8=",
                RedirectUrl = "http://localhost:5000",
                AuthenticatorTypeEnum = (byte)(EnumAuthenticatorType.Email),
                AccessTokenExpirationTime = 86400
            };
        }
    }
}
