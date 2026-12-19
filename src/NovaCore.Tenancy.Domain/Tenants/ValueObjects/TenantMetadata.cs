using NovaCore.BuildingBlock.Domain.Metadata;

namespace NovaCore.Tenancy.Domain.Tenants.ValueObjects;

/// <summary>
/// Operational settings of a tenant, read by backend services only
/// </summary>
public sealed class TenantMetadata : MetadataBase
{
    /// <summary>Key of the storage group</summary>
    public const string StorageKey = "storage";

    /// <summary>Storage limits shared by every app of the tenant</summary>
    [Metadata(StorageKey)]
    public StorageSettings? Storage { get => Get<StorageSettings>(); set => Set(value); }

    /// <summary>
    /// Copies the settings with the given storage properties changed
    /// </summary>
    /// <param name="patch">Storage settings holding only the properties to change</param>
    /// <returns>The new settings</returns>
    public TenantMetadata WithStorage(StorageSettings patch)
    {
        var merged = SettingsPatch.Merge(Storage, patch);
        merged.Validate();

        var copy = FromJson<TenantMetadata>(ToJson());
        copy.Storage = merged;

        return copy;
    }

    /// <summary>
    /// Copies the settings without a group
    /// </summary>
    /// <param name="key">Key of the group</param>
    /// <returns>The new settings</returns>
    public TenantMetadata Without(string key)
    {
        var values = new Dictionary<string, object?>(ToDictionary());
        values.Remove(key);

        return Create<TenantMetadata>(values);
    }
}
