namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class AppResourceConfig : IEntityTypeConfiguration<AppResource>
{
    public void Configure(EntityTypeBuilder<AppResource> builder)
    {
        builder.ToTable("app_resources");

        builder.ConfigureResource();
    }
}
