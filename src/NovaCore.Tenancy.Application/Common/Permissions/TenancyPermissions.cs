namespace NovaCore.Tenancy.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service
/// </summary>
public static class TenancyPermissions
{
    /// <summary>
    /// Tenant management
    /// </summary>
    public static class Tenant
    {
        /// <summary>Read tenants</summary>
        public const string View = "tenant-service:tenants:view";
        /// <summary>Change tenants</summary>
        public const string Manage = "tenant-service:tenants:manage";
    }

    /// <summary>
    /// App and app client management
    /// </summary>
    public static class App
    {
        /// <summary>Read apps and their clients</summary>
        public const string View = "tenant-service:apps:view";
        /// <summary>Change apps, their settings, content and clients</summary>
        public const string Manage = "tenant-service:apps:manage";
    }

    /// <summary>
    /// Events that kept failing
    /// </summary>
    public static class DeadLetter
    {
        /// <summary>Read events that kept failing</summary>
        public const string View = "tenant-service:dead-letters:view";
        /// <summary>Run failed events again</summary>
        public const string Manage = "tenant-service:dead-letters:manage";
    }
}
