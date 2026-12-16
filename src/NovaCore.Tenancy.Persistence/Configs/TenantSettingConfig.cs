namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class TenantSettingConfig : IEntityTypeConfiguration<TenantSetting>
{
    public void Configure(EntityTypeBuilder<TenantSetting> builder)
    {
        builder.ToTable("tenant_settings");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Key)
            .HasConversion(
                x => x.Value,
                x => SettingKey.Create(x))
            .HasMaxLength(SettingKey.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.Value)
            .IsRequired();

        builder
            .Property(x => x.IsSecret)
            .IsRequired();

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
            .HasIndex(x => new { x.TenantId, x.ServiceId, x.Key })
            .IsUnique()
            .AreNullsDistinct(false);
        builder.HasIndex(x => x.ServiceId);

        builder.ConfigureCommonFields();
    }
}
