namespace NovaCore.Tenancy.Client;

// TEMP-BB: move to NovaCore.BuildingBlock.MultiTenancy (tenant settings)
/// <summary>
/// Settings a tenant has for the current service.
/// </summary>
public interface ITenantSettingReader
{
    /// <summary>
    /// Gets the settings of a tenant, with secrets decrypted.
    /// </summary>
    /// <param name="tenantCode">Tenant code</param>
    /// <returns>Values by setting key, empty when the tenant is unknown</returns>
    Task<IReadOnlyDictionary<string, string>> GetAsync(
        string tenantCode,
        CancellationToken ct = default);
}
