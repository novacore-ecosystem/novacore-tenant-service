namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class TenantClientConfig : IEntityTypeConfiguration<TenantClient>
{
    public void Configure(EntityTypeBuilder<TenantClient> builder)
    {
        builder.ToTable("tenant_clients");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.PublicKey)
            .HasConversion(
                x => x.Value,
                x => ClientPublicKey.Create(x))
            .HasMaxLength(ClientPublicKey.Length)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(x => x.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<App>()
            .WithMany()
            .HasForeignKey(x => x.AppId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.PublicKey)
            .IsUnique();
        builder.HasIndex(x => x.TenantId);
        builder.HasIndex(x => x.AppId);

        builder.ConfigureCommonFields();
    }
}
