namespace NovaCore.Tenancy.Persistence.Configs;

public sealed class OperatorConfig : IEntityTypeConfiguration<Operator>
{
    public void Configure(EntityTypeBuilder<Operator> builder)
    {
        builder.ToTable("operators");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Username)
            .HasMaxLength(100)
            .IsRequired();

        builder
            .Property(x => x.Email)
            .HasConversion(
                x => x.Value,
                x => Email.Create(x))
            .HasMaxLength(100)
            .IsRequired();

        builder
            .Property(x => x.PasswordHash)
            .HasMaxLength(500)
            .IsRequired();

        builder
            .Property(x => x.IsRoot)
            .IsRequired();

        builder
            .Property(x => x.IsActive)
            .IsRequired();

        builder
            .HasIndex(x => x.Username)
            .IsUnique();
        builder
            .HasIndex(x => x.Email)
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
