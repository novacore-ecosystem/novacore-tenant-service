namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class ServiceDefinitionConfig : IEntityTypeConfiguration<ServiceDefinition>
{
    public void Configure(EntityTypeBuilder<ServiceDefinition> builder)
    {
        builder.ToTable("services");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Code)
            .HasConversion(
                x => x.Value,
                x => ServiceCode.Create(x))
            .HasMaxLength(ServiceCode.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .Property(x => x.Description)
            .HasMaxLength(1000);

        builder
            .Property(x => x.IsActive)
            .IsRequired();

        builder
            .HasMany(x => x.ConnectionTemplates)
            .WithOne()
            .HasForeignKey(x => x.ServiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => x.Code)
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
