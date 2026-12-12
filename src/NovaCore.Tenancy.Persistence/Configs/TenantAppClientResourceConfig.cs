namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class TenantAppClientResourceConfig : IEntityTypeConfiguration<TenantAppClientResource>
{
    public void Configure(EntityTypeBuilder<TenantAppClientResource> builder)
    {
        builder.ToTable("tenant_app_client_resources");

        builder.ConfigureResource();
    }
}
