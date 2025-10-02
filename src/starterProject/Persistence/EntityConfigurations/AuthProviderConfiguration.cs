using ArchForge.Core.Security.Enums;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;
public class AuthProviderConfiguration : IEntityTypeConfiguration<AuthProvider>
{
    public const string TableName = "AuthProviders";
    public const string TableSchemaName = "Lookups";
    public const string TableFullName = "Lookups.AuthProviders";
    public void Configure(EntityTypeBuilder<AuthProvider> builder)
    {
        builder.Ignore(i => i.IsActive);
        builder.Ignore(i => i.ModifiedBy);
        builder.Ignore(i => i.ModifiedDate);

        builder.ToTable(TableName, TableSchemaName).HasKey(ap => ap.Id);
        builder.Property(ap => ap.Id).HasColumnName("AuthProviderId").ValueGeneratedNever();
        builder.Property(ap => ap.Name).HasColumnName("Name").HasMaxLength(50).IsRequired();
        builder.HasIndex(ap => ap.Name).IsUnique().HasFilter("IsDeleted = 0");
        builder.Property(ap => ap.Description).HasColumnName("Description").HasMaxLength(255).IsRequired();
        builder.Property(ap => ap.SortOrder).HasColumnName("SortOrder").IsRequired().HasDefaultValue(0);
        builder.Property(ap => ap.IsDeleted).HasColumnName("IsDeleted").IsRequired(false).HasDefaultValueSql("0");

        builder.HasQueryFilter(ap => ap.IsDeleted == false);

        builder.HasData(_seeds);

        builder.HasBaseType((string)null!);
    }
    private IEnumerable<AuthProvider> _seeds
    {
        get
        {
            IEnumerable<AuthProvider> providers = getFeatureAuthProviders();
            foreach (AuthProvider provider in providers)
                yield return provider;
        }
    }

    private IEnumerable<AuthProvider> getFeatureAuthProviders()
    {
        List<AuthProvider> featureAuthProviders =
        [
                new() { Id = (byte)EnumAuthProvider.Local, Name = "Local", Description = "Lokal", SortOrder = 10 },
                new() { Id = (byte)EnumAuthProvider.Google, Name = "Google", Description = "Google", SortOrder = 20 },
                new() { Id = (byte)EnumAuthProvider.Facebook, Name = "Facebook", Description = "Facebook", SortOrder = 30 },
        ];

        return featureAuthProviders;
    }
}

