using NovaCore.Tenancy.Domain.Entities.Clients;

namespace NovaCore.Tenancy.Persistence.Configs;

internal static class ClientConfigExtensions
{
    /// <summary>
    /// Maps the part every client shares.
    /// </summary>
    /// <param name="builder">Entity builder</param>
    /// <typeparam name="T">Client type</typeparam>
    internal static void ConfigureClient<T>(this EntityTypeBuilder<T> builder)
        where T : ClientBase
    {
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

        builder.Property(x => x.Metadata)
            .HasMetadataConversion();

        builder.HasIndex(x => x.PublicKey)
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
