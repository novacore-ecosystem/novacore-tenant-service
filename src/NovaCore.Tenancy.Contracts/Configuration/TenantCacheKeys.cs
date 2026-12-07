namespace NovaCore.Tenancy.Contracts.Configuration;

/// <summary>
/// Shared cache keys of tenant configuration.
/// </summary>
public static class TenantCacheKeys
{
    private const string _prefix = "tenancy";

    /// <summary>
    /// Key of the document of a tenant for a service.
    /// </summary>
    /// <param name="serviceCode">Service code</param>
    /// <param name="tenantCode">Tenant code</param>
    /// <returns>The cache key</returns>
    public static string Configuration(
        string serviceCode,
        string tenantCode) => $"{_prefix}:config:{serviceCode}:{tenantCode}";

    /// <summary>
    /// Pattern of every service document of a tenant.
    /// </summary>
    /// <param name="tenantCode">Tenant code</param>
    /// <returns>The key pattern</returns>
    public static string ConfigurationPattern(string tenantCode) => $"{_prefix}:config:*:{tenantCode}";

    /// <summary>
    /// Key of the oldest version a cached document may have.
    /// </summary>
    /// <param name="tenantCode">Tenant code</param>
    /// <returns>The cache key</returns>
    public static string Version(string tenantCode) => $"{_prefix}:version:{tenantCode}";
}
