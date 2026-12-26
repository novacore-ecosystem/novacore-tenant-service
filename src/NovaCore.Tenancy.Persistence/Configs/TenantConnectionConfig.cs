namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class TenantConnectionConfig : IEntityTypeConfiguration<TenantConnection>
{
    public void Configure(EntityTypeBuilder<TenantConnection> builder)
    {
        builder.ToTable("tenant_connections");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Name)
            .HasConversion(
                x => x.Value,
                x => ConnectionName.Create(x))
            .HasMaxLength(ConnectionName.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.Provider)
            .IsRequired();

        builder
            .Property(x => x.Value)
            .HasConversion(
                x => x.Value,
                x => EncryptedValue.Create(x))
            .IsRequired();

        builder
            .Property(x => x.Note)
            .HasMaxLength(TenantConnection.MaxNoteLength);

        builder
            .Property(x => x.LastCheckError)
            .HasMaxLength(500);

        builder
            .HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(x => x.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne<ServiceDefinition>()
            .WithMany()
            .HasForeignKey(x => x.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => new { x.TenantId, x.ServiceId, x.Name })
            .IsUnique();
        builder.HasIndex(x => x.ServiceId);

        builder.ConfigureCommonFields();
    }
}
