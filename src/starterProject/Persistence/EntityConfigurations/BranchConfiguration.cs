using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;
public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public const string TableName = "Branches";
    public const string TableSchemaName = "Organization";
    public const string TableFullName = "Organization.Branches";
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.Ignore(i => i.ModifiedBy);
        builder.Ignore(i => i.ModifiedDate);

        builder.ToTable(TableName, TableSchemaName).HasKey(bo => bo.Id);
        builder.Property(bo => bo.Id).HasColumnName("BranchId").ValueGeneratedNever();
        builder.Property(bo => bo.BranchEnum).HasColumnName("BranchEnum").IsRequired();
        builder.Property(bo => bo.Name).HasColumnName("Name").HasMaxLength(50).IsRequired();
        builder.Property(bo => bo.NameCode).HasColumnName("NameCode").HasMaxLength(50).IsRequired();
        builder.HasIndex(bo => bo.NameCode).IsUnique().HasFilter("IsDeleted = 0");
        builder.Property(bo => bo.Code).HasColumnName("Code").HasMaxLength(50).IsRequired();
        builder.HasIndex(bo => bo.Code).IsUnique().HasFilter("IsDeleted = 0");
        builder.Property(bo => bo.SortOrder).HasColumnName("SortOrder").IsRequired().HasDefaultValue(0);
        builder.Property(bo => bo.IsActive).HasColumnName("IsActive").IsRequired(false).HasDefaultValueSql("1");
        builder.Property(bo => bo.IsDeleted).HasColumnName("IsDeleted").IsRequired(false).HasDefaultValueSql("0");

        builder.HasQueryFilter(bo => bo.IsDeleted == false);

        builder.HasData(_seeds);

    }
    private IEnumerable<Branch> _seeds
    {
        get
        {
            IEnumerable<Branch> types = getFeatureBranches();
            foreach (Branch type in types)
                yield return type;
        }
    }

    private IEnumerable<Branch> getFeatureBranches()
    {
        byte id = 0;
        List<Branch> featureBranches =
        [
            new Branch { Id = ++id, Code = "IST", Name = "Istanbul", BranchEnum = 1, SortOrder= 0, IsActive = true },
            new Branch { Id = ++id, Code = "ANT", Name = "Antalya", BranchEnum = 2,SortOrder= 10, IsActive = true },
            new Branch { Id = ++id, Code = "KKTC", Name = "KKTC", BranchEnum = 4, IsActive = true },
        ];
        return featureBranches;
    }
}
