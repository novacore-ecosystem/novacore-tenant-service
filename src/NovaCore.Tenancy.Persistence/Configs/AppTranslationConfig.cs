namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class AppTranslationConfig : IEntityTypeConfiguration<AppTranslation>
{
    public void Configure(EntityTypeBuilder<AppTranslation> builder)
    {
        builder.ToTable("app_translations");

        builder.HasKey(x => new { x.Id, x.LanguageCode });

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.LanguageCode)
            .HasConversion(
                x => x.Value,
                x => LanguageCode.Create(x))
            .HasMaxLength(10)
            .IsRequired();

        builder
            .Property(x => x.DisplayName)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .Property(x => x.Description)
            .HasMaxLength(1000);

        builder.ConfigureCommonFields();
    }
}
