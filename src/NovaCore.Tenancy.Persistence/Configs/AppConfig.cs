namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class AppConfig : IEntityTypeConfiguration<App>
{
    public void Configure(EntityTypeBuilder<App> builder)
    {
        builder.ToTable("apps");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Code)
            .HasConversion(
                x => x.Value,
                x => AppCode.Create(x))
            .HasMaxLength(AppCode.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .Property(x => x.Description)
            .HasMaxLength(1000);

        builder
            .Property(x => x.IsSystem)
            .HasDefaultValue(false);

        builder
            .Property(x => x.IsActive)
            .IsRequired();

        builder.ConfigureBootstrapOwner<App, AppResource>();

        builder
            .HasMany(x => x.Translations)
            .WithOne()
            .HasForeignKey(x => x.Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => x.Code)
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
