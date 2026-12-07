namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class TenantAppResourceConfig : IEntityTypeConfiguration<TenantAppResource>
{
    public void Configure(EntityTypeBuilder<TenantAppResource> builder)
    {
        builder.ToTable("tenant_app_resources");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.LanguageCode)
            .HasConversion(
                x => x == null ? null : x.Value,
                x => x == null ? null : LanguageCode.Create(x))
            .HasMaxLength(10);

        builder.Property(x => x.ConfigurationJson)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(x => x.DictionaryJson)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.HasIndex(x => new { x.TenantAppId, x.LanguageCode })
            .IsUnique()
            .AreNullsDistinct(false);

        builder.ConfigureCommonFields();
    }
}
