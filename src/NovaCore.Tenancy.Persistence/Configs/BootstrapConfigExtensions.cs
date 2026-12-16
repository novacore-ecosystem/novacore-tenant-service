using NovaCore.Tenancy.Domain.Entities.Bootstrap;

namespace NovaCore.Tenancy.Persistence.Configs;

internal static class BootstrapConfigExtensions
{
    /// <summary>
    /// Maps the revision, the settings and the content of an owner
    /// </summary>
    /// <param name="builder">Entity builder</param>
    /// <typeparam name="TOwner">Owner type</typeparam>
    /// <typeparam name="TResource">Content type</typeparam>
    internal static void ConfigureBootstrapOwner<TOwner, TResource>(
        this EntityTypeBuilder<TOwner> builder)
        where TOwner : BootstrapOwner<TResource>
        where TResource : ResourceBase
    {
        builder
            .Property(x => x.Revision)
            .IsRequired();

        builder
            .Property(x => x.Metadata)
            .HasMetadataConversion();

        builder
            .HasMany(x => x.Resources)
            .WithOne()
            .HasForeignKey(x => x.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    /// <summary>
    /// Maps the content of one language
    /// </summary>
    /// <param name="builder">Entity builder</param>
    /// <typeparam name="TResource">Content type</typeparam>
    internal static void ConfigureResource<TResource>(
        this EntityTypeBuilder<TResource> builder)
        where TResource : ResourceBase
    {
        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.LanguageCode)
            .HasConversion(
                x => x == null ? null : x.Value,
                x => x == null
                    ? null
                    : LanguageCode.Create(x))
            .HasMaxLength(10);

        builder
            .Property(x => x.ConfigurationJson)
            .HasColumnType("jsonb")
            .IsRequired();

        builder
            .Property(x => x.DictionaryJson)
            .HasColumnType("jsonb")
            .IsRequired();

        builder
            .HasIndex(x => new { x.OwnerId, x.LanguageCode })
            .IsUnique()
            .AreNullsDistinct(false);

        builder.ConfigureCommonFields();
    }
}
