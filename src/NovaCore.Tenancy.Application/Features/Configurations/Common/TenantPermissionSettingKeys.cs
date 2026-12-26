namespace NovaCore.Tenancy.Application.Features.Configurations.Common;

/// <summary>
/// Reserved setting keys that carry the permission scope of a tenant on each app
/// </summary>
/// <remarks>
/// The values come from the tenant app itself and replace any stored setting under the same prefix.
/// The keys-setting is a JSON array of permission keys; the version rises on every change of the scope.
/// </remarks>
public static class TenantPermissionSettingKeys
{
    private const string _prefix = "Permissions:";

    /// <summary>
    /// Gets the key of the switch that turns the scope of an app on
    /// </summary>
    /// <param name="appId">App id</param>
    /// <returns>The setting key</returns>
    public static string BoundaryEnabled(Guid appId) => $"{_prefix}{appId:D}:Boundary:Enabled";

    /// <summary>
    /// Gets the key of the permission keys in the scope of an app
    /// </summary>
    /// <param name="appId">App id</param>
    /// <returns>The setting key</returns>
    public static string BoundaryKeys(Guid appId) => $"{_prefix}{appId:D}:Boundary:Keys";

    /// <summary>
    /// Gets the key of the scope version of an app
    /// </summary>
    /// <param name="appId">App id</param>
    /// <returns>The setting key</returns>
    public static string Version(Guid appId) => $"{_prefix}{appId:D}:Version";

    /// <summary>
    /// Whether a setting key belongs to the reserved permission settings
    /// </summary>
    /// <param name="key">Setting key</param>
    /// <returns>True when reserved</returns>
    public static bool IsReserved(string key)
        => key.StartsWith(_prefix, StringComparison.OrdinalIgnoreCase);
}
