namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class TenantAppConfig : IEntityTypeConfiguration<TenantApp>
{
    public void Configure(EntityTypeBuilder<TenantApp> builder)
    {
        builder.ToTable("tenant_apps");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.SettingsJson)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(x => x.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<App>()
            .WithMany()
            .HasForeignKey(x => x.AppId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Resources)
            .WithOne()
            .HasForeignKey(x => x.TenantAppId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.TenantId, x.AppId })
            .IsUnique();
        builder.HasIndex(x => x.AppId);

        builder.ConfigureCommonFields();
    }
}
