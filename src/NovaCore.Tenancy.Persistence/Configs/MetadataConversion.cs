using Microsoft.EntityFrameworkCore.ChangeTracking;
using NovaCore.BuildingBlock.Domain.Metadata;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.Persistence.Configs;

internal static class MetadataConversion
{
    /// <summary>
    /// Stores the settings as a jsonb document and tracks changes made in place
    /// </summary>
    /// <param name="property">Property builder</param>
    /// <returns>The same builder</returns>
    internal static PropertyBuilder<AppMetadata> HasMetadataConversion(
        this PropertyBuilder<AppMetadata> property)
        => property
            .HasConversion(
                x => x.ToJson(),
                x => MetadataBase.FromJson<AppMetadata>(x),
                new ValueComparer<AppMetadata>(
                    (a, b) => a!.ToJson() == b!.ToJson(),
                    x => x.ToJson().GetHashCode(),
                    x => MetadataBase.FromJson<AppMetadata>(x.ToJson())))
            .HasColumnType("jsonb")
            .IsRequired();
}
