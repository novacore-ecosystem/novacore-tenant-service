namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class TenantAppResourceConfig : IEntityTypeConfiguration<TenantAppResource>
{
    public void Configure(EntityTypeBuilder<TenantAppResource> builder)
    {
        builder.ToTable("tenant_app_resources");

        builder.ConfigureResource();
    }
}
