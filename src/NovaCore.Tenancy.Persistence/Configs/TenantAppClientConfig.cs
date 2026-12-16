namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class TenantAppClientConfig : IEntityTypeConfiguration<TenantAppClient>
{
    public void Configure(EntityTypeBuilder<TenantAppClient> builder)
    {
        builder.ToTable("tenant_app_clients");

        builder.ConfigureClient<TenantAppClient, TenantAppClientResource>();

        builder
            .HasOne<TenantApp>()
            .WithMany()
            .HasForeignKey(x => x.TenantAppId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.TenantAppId);
    }
}
