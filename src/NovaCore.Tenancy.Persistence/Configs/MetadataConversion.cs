using Microsoft.EntityFrameworkCore.ChangeTracking;
using NovaCore.BuildingBlock.Domain.Metadata;

namespace NovaCore.Tenancy.Persistence.Configs;

internal static class MetadataConversion
{
    /// <summary>
    /// Stores the settings as a jsonb document and tracks changes made in place
    /// </summary>
    /// <param name="property">Property builder</param>
    /// <typeparam name="TMetadata">Settings type</typeparam>
    /// <returns>The same builder</returns>
    internal static PropertyBuilder<TMetadata> HasMetadataConversion<TMetadata>(
        this PropertyBuilder<TMetadata> property)
        where TMetadata : MetadataBase, new()
        => property
            .HasConversion(
                x => x.ToJson(),
                x => MetadataBase.FromJson<TMetadata>(x),
                new ValueComparer<TMetadata>(
                    (a, b) => a!.ToJson() == b!.ToJson(),
                    x => x.ToJson().GetHashCode(),
                    x => MetadataBase.FromJson<TMetadata>(x.ToJson())))
            .HasColumnType("jsonb")
            .IsRequired();
}
