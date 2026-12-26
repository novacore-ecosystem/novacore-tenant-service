namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class TenantConfig : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("tenants");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Code)
            .HasConversion(
                x => x.Value,
                x => TenantCode.Create(x))
            .HasMaxLength(TenantCode.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .Property(x => x.LogoUrl)
            .HasMaxLength(500);

        builder
            .Property(x => x.FaviconUrl)
            .HasMaxLength(500);

        builder
            .Property(x => x.Status)
            .IsRequired();

        builder
            .Property(x => x.Version)
            .IsRequired();

        builder
            .Property(x => x.PermissionBoundaryEnabled)
            .IsRequired();

        builder
            .Property(x => x.PermissionKeys)
            .IsRequired();

        builder
            .HasIndex(x => x.Code)
            .IsUnique();
        builder.HasIndex(x => x.Status);

        builder.ConfigureCommonFields();
    }
}
