namespace NovaCore.Tenancy.Application.Features.Configurations.Common;

/// <summary>
/// Reserved setting keys that carry the permission scope of a tenant
/// </summary>
/// <remarks>
/// The values come from the tenant itself and replace any stored setting with the same key.
/// <see cref="BoundaryKeys"/> is a JSON array of permission keys.
/// </remarks>
public static class TenantPermissionSettingKeys
{
    /// <summary>Setting key of the switch that turns the scope on</summary>
    public const string BoundaryEnabled = "Permissions:Boundary:Enabled";
    /// <summary>Setting key of the permission keys in the scope</summary>
    public const string BoundaryKeys = "Permissions:Boundary:Keys";
}
