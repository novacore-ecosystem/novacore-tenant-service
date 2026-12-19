namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class ServiceConnectionTemplateConfig : IEntityTypeConfiguration<ServiceConnectionTemplate>
{
    public void Configure(EntityTypeBuilder<ServiceConnectionTemplate> builder)
    {
        builder.ToTable("service_connection_templates");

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
            .Property(x => x.Template)
            .HasConversion(
                x => x.Value,
                x => EncryptedValue.Create(x))
            .IsRequired();

        builder
            .HasIndex(x => new { x.ServiceId, x.Name })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
