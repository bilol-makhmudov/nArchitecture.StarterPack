using Application.Features.Auth.Constants;
using Application.Features.LoginGroups.Constants;
using Application.Features.UserLogins.Constants;
using ArchForge.Core.Security.Enums;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class AppPermissionConfiguration : IEntityTypeConfiguration<AppPermission>
{
    public const string TableName = "AppPermissions";
    public const string TableSchemaName = "Security";
    public const string TableFullName = "Security.AppPermissions";
    public void Configure(EntityTypeBuilder<AppPermission> builder)
    {
        builder.ToTable(TableName, TableSchemaName).HasKey(ap => ap.Id);
        builder.Property(ap => ap.Id).HasColumnName("AppPermissionId").IsRequired();
        builder.Property(ap => ap.AppPermissionTypeId).HasColumnName("AppPermissionTypeId").IsRequired();
        builder.Property(ap => ap.ParentAppPermissionId).HasColumnName("ParentAppPermissionId");
        builder.Property(ap => ap.Hierarchy).HasColumnName("Hierarchy");
        builder.Property(ap => ap.GroupName).HasMaxLength(255).HasColumnName("GroupName").IsRequired();
        builder.Property(ap => ap.Name).HasMaxLength(255).HasColumnName("Name").IsRequired();
        builder.Property(ap => ap.Description).HasMaxLength(255).HasColumnName("Description").IsRequired();
        builder.Property(ap => ap.Secured).HasColumnName("Secured").IsRequired();
        builder.Property(ap => ap.SortId).HasColumnName("SortId").IsRequired();
        builder.Property(ap => ap.ModifiedBy).IsRequired(false);

        builder.Property(ap => ap.ModifiedDate).HasColumnName("ModifiedDate").HasColumnType("smalldatetime").HasDefaultValueSql("GETDATE()").IsRequired();
        builder.Property(ap => ap.IsActive).HasColumnName("IsActive").IsRequired(false).HasDefaultValueSql("1");
        builder.Property(ap => ap.IsDeleted).HasColumnName("IsDeleted").IsRequired(false).HasDefaultValueSql("0");

        builder.HasQueryFilter(ap => ap.IsDeleted == false);

        builder.HasOne(ag => ag.ModifiedUser).WithMany().HasForeignKey(cr => cr.ModifiedBy).IsRequired(false).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(uap => uap.AppPermissionType);
        builder.HasOne(uap => uap.AppSetting);


        builder.HasData(_seeds);

        builder.HasBaseType((string)null!);
    }

    public static int MainApplicationId { get; } = 1;

    private IEnumerable<AppPermission> _seeds
    {
        get
        {
            IEnumerable<AppPermission> featureAppPermissions = getFeatureAppPermissions();
            foreach (AppPermission permission in featureAppPermissions)
                yield return permission;
        }
    }
    private IEnumerable<AppPermission> getFeatureAppPermissions()
    {
        List<AppPermission> featureAppPermissions = new();

        var id = 0;
        featureAppPermissions.Add(new()
        {
            Id = ++id,
            Name = "InterLimousine",
            GroupName = "InterLimousine",
            Description = "God Permission for InterLimousine",
            IsSelectable = true,
            AppPermissionTypeId = (byte)EnumAppPermissionType.Application,
            Hierarchy = HierarchyId.GetRoot(),
            ParentAppPermissionId = null
        });

        #region Auth

        featureAppPermissions.AddRange(
            [
                new() { Id = ++id, GroupName = "Güvenlik", Name = AuthAppPermissions.RevokeToken, Description = "Token iptal", IsSelectable = true, AppPermissionTypeId = (byte)EnumAppPermissionType.API, Hierarchy =  HierarchyId.GetRoot().GetDescendant(null, null), ParentAppPermissionId = MainApplicationId },
            ]
        );

        #endregion

        #region UserLogin
        featureAppPermissions.AddRange(
            [
                new() { Id = ++id, GroupName = "Kullanicilar", Name = UserLoginAppPermissions.List, Description = "Kullanici Listeleme", IsSelectable = true,  AppPermissionTypeId = (byte)EnumAppPermissionType.API, Hierarchy = HierarchyId.GetRoot().GetDescendant(null, null), ParentAppPermissionId = MainApplicationId },
                new() { Id = ++id, GroupName = "Kullanicilar", Name = UserLoginAppPermissions.Read, Description = "Kullanici Görüntüleme", IsSelectable = false,  AppPermissionTypeId = (byte)EnumAppPermissionType.API, Hierarchy = HierarchyId.GetRoot().GetDescendant(null, null), ParentAppPermissionId = MainApplicationId },
                new() { Id = ++id, GroupName = "Kullanicilar", Name = UserLoginAppPermissions.Invite, Description = "Kullanici Daveti Gönderme", IsSelectable = true,  AppPermissionTypeId = (byte)EnumAppPermissionType.API, Hierarchy = HierarchyId.GetRoot().GetDescendant(null, null), ParentAppPermissionId = MainApplicationId },
                new() { Id = ++id, GroupName = "Kullanicilar", Name = UserLoginAppPermissions.Update, Description = "Kullanici Güncelleme", IsSelectable = true,  AppPermissionTypeId = (byte)EnumAppPermissionType.API, Hierarchy = HierarchyId.GetRoot().GetDescendant(null, null), ParentAppPermissionId = MainApplicationId },
                new() { Id = ++id, GroupName = "Kullanicilar", Name = UserLoginAppPermissions.Delete, Description = "Kullanici Silme", IsSelectable = true,  AppPermissionTypeId = (byte)EnumAppPermissionType.API, Hierarchy = HierarchyId.GetRoot().GetDescendant(null, null), ParentAppPermissionId = MainApplicationId },

            ]
        );

        #endregion

        #region LoginGroup
        featureAppPermissions.AddRange(
            [
                new() { Id = ++id, GroupName = "Kullanici Gruplari", Name = LoginGroupAppPermissions.List, Description = "Kullanici Grubu Listeleme", IsSelectable = true, AppPermissionTypeId = (byte)EnumAppPermissionType.API, Hierarchy = HierarchyId.GetRoot().GetDescendant(null, null), ParentAppPermissionId = MainApplicationId },
                new() { Id = ++id, GroupName = "Kullanici Gruplari", Name = LoginGroupAppPermissions.Read, Description = "Kullanici Grubu Görüntüleme", IsSelectable = false, AppPermissionTypeId = (byte)EnumAppPermissionType.API, Hierarchy = HierarchyId.GetRoot().GetDescendant(null, null), ParentAppPermissionId = MainApplicationId },
                new() { Id = ++id, GroupName = "Kullanici Gruplari", Name = LoginGroupAppPermissions.Create, Description = "Kullanici Grubu Olusturma", IsSelectable = true,  AppPermissionTypeId = (byte)EnumAppPermissionType.API, Hierarchy = HierarchyId.GetRoot().GetDescendant(null, null), ParentAppPermissionId = MainApplicationId },
                new() { Id = ++id, GroupName = "Kullanici Gruplari", Name = LoginGroupAppPermissions.Update, Description = "Kullanici Grubu Güncelleme", IsSelectable = true,  AppPermissionTypeId = (byte)EnumAppPermissionType.API, Hierarchy = HierarchyId.GetRoot().GetDescendant(null, null), ParentAppPermissionId = MainApplicationId },
                new() { Id = ++id, GroupName = "Kullanici Gruplari", Name = LoginGroupAppPermissions.Delete, Description = "Kullanici GrubuSilme", IsSelectable = true,  AppPermissionTypeId = (byte)EnumAppPermissionType.API, Hierarchy = HierarchyId.GetRoot().GetDescendant(null, null), ParentAppPermissionId = MainApplicationId },
            ]
        );

        #endregion

        return featureAppPermissions;
    }
}
