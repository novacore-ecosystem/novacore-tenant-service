namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class AppClientResourceConfig : IEntityTypeConfiguration<AppClientResource>
{
    public void Configure(EntityTypeBuilder<AppClientResource> builder)
    {
        builder.ToTable("app_client_resources");

        builder.ConfigureResource();
    }
}
