namespace NovaCore.Tenancy.Contracts.Configuration;

/// <summary>
/// Merged configuration of one tenant for one service, as cached and served.
/// </summary>
public sealed record TenantConfigurationDocument(
    Guid TenantId,
    string TenantCode,
    string Name,
    int Status,
    int Version,
    IReadOnlyList<TenantConnectionDocument> Connections,
    IReadOnlyList<TenantSettingDocument> Settings);

/// <summary>
/// A named connection; the value is encrypted with the distribution key.
/// </summary>
public sealed record TenantConnectionDocument(
    string Name,
    int Provider,
    string EncryptedValue);

/// <summary>
/// A setting; a secret value is encrypted with the distribution key.
/// </summary>
public sealed record TenantSettingDocument(
    string Key,
    string Value,
    bool IsSecret);
