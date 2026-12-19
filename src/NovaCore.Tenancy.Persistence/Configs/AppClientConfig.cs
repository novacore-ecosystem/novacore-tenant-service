namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class AppClientConfig : IEntityTypeConfiguration<AppClient>
{
    public void Configure(EntityTypeBuilder<AppClient> builder)
    {
        builder.ToTable("app_clients");

        builder.ConfigureClient<AppClient, AppClientResource>();

        builder
            .HasOne<App>()
            .WithMany()
            .HasForeignKey(x => x.AppId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.AppId);
    }
}
