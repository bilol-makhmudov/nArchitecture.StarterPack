using ArchForge.Core.Security.Enums;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;
public class AppPermissionTypeConfiguration : IEntityTypeConfiguration<AppPermissionType>
{
    public const string TableName = "AppPermissionTypes";
    public const string TableSchemaName = "Security";
    public const string TableFullName = "Security.AppPermissionTypes";
    public void Configure(EntityTypeBuilder<AppPermissionType> builder)
    {
        builder.ToTable(TableName, TableSchemaName).HasKey(apt => apt.Id);
        builder.Property(apt => apt.Id).HasColumnName("AppPermissionTypeId").ValueGeneratedNever();
        builder.Property(apt => apt.Name).HasColumnName("Name").HasMaxLength(50).IsRequired();
        builder.HasIndex(apt => apt.Name).IsUnique().HasFilter("IsDeleted = 0");
        builder.Property(apt => apt.ModifiedBy).IsRequired(false);
        builder.Property(apt => apt.ModifiedDate).HasColumnName("ModifiedDate").HasColumnType("smalldatetime").HasDefaultValueSql("GETDATE()").IsRequired();
        builder.Property(apt => apt.IsActive).HasColumnName("IsActive").IsRequired(false).HasDefaultValueSql("1");
        builder.Property(apt => apt.IsDeleted).HasColumnName("IsDeleted").IsRequired(false).HasDefaultValueSql("0");

        builder.HasQueryFilter(apt => apt.IsDeleted == false);

        builder.HasOne(ag => ag.ModifiedUser).WithMany().HasForeignKey(cr => cr.ModifiedBy).IsRequired(false).OnDelete(DeleteBehavior.SetNull);

        builder.HasData(_seeds);

        builder.HasBaseType((string)null!);
    }
    private IEnumerable<AppPermissionType> _seeds
    {
        get
        {
            IEnumerable<AppPermissionType> featureAppPermissionTypess = getFeatureAppPermissionTypes();
            foreach (AppPermissionType permissionType in featureAppPermissionTypess)
                yield return permissionType;
        }
    }

    private IEnumerable<AppPermissionType> getFeatureAppPermissionTypes()
    {
        List<AppPermissionType> featureAppPermissionTypes = new();

        featureAppPermissionTypes.AddRange(
          [
              new() { Id = (byte)EnumAppPermissionType.Application, Name = "Application"},
              new() { Id = (byte)EnumAppPermissionType.Module, Name = "Module"},
              new() { Id = (byte)EnumAppPermissionType.Form, Name = "Form"},
              new() { Id = (byte)EnumAppPermissionType.Control, Name = "Control"},
              new() { Id = (byte)EnumAppPermissionType.Function, Name = "Function"},
              new() { Id = (byte)EnumAppPermissionType.API, Name = "API"},

          ]
        );

        return featureAppPermissionTypes;
    }
}
