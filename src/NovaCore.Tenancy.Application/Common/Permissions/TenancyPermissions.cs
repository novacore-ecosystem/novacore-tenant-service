namespace NovaCore.Tenancy.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service.
/// </summary>
public static class TenancyPermissions
{
    /// <summary>
    /// Tenant management.
    /// </summary>
    public static class Tenant
    {
        /// <summary>Read tenants.</summary>
        public const string View = "tenant:view";
        /// <summary>Change tenants.</summary>
        public const string Manage = "tenant:manage";
    }

    /// <summary>
    /// App and app client management.
    /// </summary>
    public static class App
    {
        /// <summary>Read apps and their clients.</summary>
        public const string View = "app:view";
        /// <summary>Change apps, their settings, content and clients.</summary>
        public const string Manage = "app:manage";
    }
}
