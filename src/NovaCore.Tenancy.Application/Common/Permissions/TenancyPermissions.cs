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
}
