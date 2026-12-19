namespace NovaCore.Tenancy.Domain.Tenants.ValueObjects;

/// <summary>
/// Storage limits of a tenant
/// </summary>
public sealed class StorageSettings
{
    /// <summary>Total bytes the tenant may store</summary>
    public long? QuotaBytes { get; set; }
    /// <summary>Largest single file in bytes</summary>
    public long? MaxFileSizeBytes { get; set; }

    /// <summary>
    /// Throws when the limits are not usable
    /// </summary>
    public void Validate()
    {
        if (QuotaBytes <= 0)
            throw ExceptionFactory.ValueTooSmall("Storage quota must be greater than zero.");

        if (MaxFileSizeBytes <= 0)
            throw ExceptionFactory.ValueTooSmall("Maximum file size must be greater than zero.");

        if (MaxFileSizeBytes > QuotaBytes)
            throw ExceptionFactory.InvalidRange("Maximum file size cannot exceed the storage quota.");
    }
}
