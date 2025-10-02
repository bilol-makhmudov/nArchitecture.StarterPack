using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;
public class LoginGroupAppPermissionConfiguration : IEntityTypeConfiguration<LoginGroupAppPermission>
{
    public const string TableName = "LoginGroupAppPermissions";
    public const string TableSchemaName = "Security";
    public const string TableFullName = "Security.LoginGroupAppPermissions";
    public void Configure(EntityTypeBuilder<LoginGroupAppPermission> builder)
    {
        builder.ToTable(TableName, TableSchemaName).HasKey(lgap => lgap.Id);

        builder.Property(lgap => lgap.Id).HasColumnName("LoginGroupAppPermissionId").UseIdentityColumn();
        builder.Property(lgap => lgap.AppPermissionId).HasColumnName("AppPermissionId").IsRequired();
        builder.Property(lgap => lgap.LoginGroupId).HasColumnName("LoginGroupId").IsRequired();
        builder.Property(lgap => lgap.ModifiedBy).IsRequired(false);
        builder.Property(lgap => lgap.ModifiedDate).HasColumnName("ModifiedDate").HasColumnType("smalldatetime").HasDefaultValueSql("GETDATE()").IsRequired();
        builder.Property(lgap => lgap.IsActive).HasColumnName("IsActive").IsRequired(false).HasDefaultValueSql("1");
        builder.Property(lgap => lgap.IsDeleted).HasColumnName("IsDeleted").IsRequired(false).HasDefaultValueSql("0");

        builder.HasQueryFilter(lgap => lgap.IsDeleted == false);

        builder.HasOne(sr => sr.ModifiedUser).WithMany().HasForeignKey(cr => cr.ModifiedBy).IsRequired(false).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(lgap => lgap.AppPermission);
        builder.HasOne(lgap => lgap.LoginGroup);

        builder.HasData(_seeds);

        builder.HasBaseType((string)null!);
    }

    private IEnumerable<LoginGroupAppPermission> _seeds
    {
        get
        {
            var id = 0;

            #region SystemGod
            yield return new()
            {
                Id = ++id,
                AppPermissionId = AppPermissionConfiguration.MainApplicationId,
                LoginGroupId = LoginGroupConfiguration.SystemGodId,
            };
            #endregion

            IEnumerable<LoginGroupAppPermission> CreateRange(int loginGroupId, int beginId, int endId)
            {

                for (int i = beginId; i <= endId; i++)
                {
                    yield return new LoginGroupAppPermission
                    {
                        Id = ++id,
                        LoginGroupId = loginGroupId,
                        AppPermissionId = i,
                    };
                }
            }

            foreach (var seed in CreateRange(loginGroupId: LoginGroupConfiguration.BranchAdminId, beginId: AppPermissionConfiguration.MainApplicationId, endId: 192))
                yield return seed;

        }

    }
}
