using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;
public class ChangeLogConfiguration : IEntityTypeConfiguration<ChangeLog>
{
    public const string TableName = "ChangeLogs";
    public const string TableSchemaName = "Auditing";
    public const string TableFullName = "Auditing.ChangeLogs";
    public void Configure(EntityTypeBuilder<ChangeLog> builder)
    {
        builder.ToTable(TableName, TableSchemaName).HasKey(ch => ch.Id);

        builder.Property(ch => ch.Id).HasColumnName("ChangeLogId").UseIdentityColumn();
        builder.Property(ch => ch.EntityName).HasColumnName("EntityName").HasMaxLength(255);
        builder.Property(ch => ch.ChangeLogJson).HasColumnName("ChangeLogJson").HasColumnType("nvarchar(max)").IsRequired();
    }
}
