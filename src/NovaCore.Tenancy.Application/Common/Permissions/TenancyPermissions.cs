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
        /// <summary>Create</summary>
        public const string Create = "tenant-service:tenants:create";
        /// <summary>Change</summary>
        public const string Update = "tenant-service:tenants:update";
        /// <summary>Change which permissions are granted</summary>
        public const string AssignPermission = "tenant-service:tenants:assign-permission";
        /// <summary>Add admins and send invitations</summary>
        public const string InviteAdmin = "tenant-service:tenants:invite-admin";
        /// <summary>Create client keys</summary>
        public const string CreateClient = "tenant-service:tenants:create-client";
        /// <summary>Revoke client keys</summary>
        public const string RevokeClient = "tenant-service:tenants:revoke-client";
        /// <summary>Initialize</summary>
        public const string Initialize = "tenant-service:tenants:initialize";
        /// <summary>Read connections</summary>
        public const string ViewConnections = "tenant-service:tenants:view-connections";
        /// <summary>Change connections</summary>
        public const string UpdateConnections = "tenant-service:tenants:update-connections";
    }

    /// <summary>
    /// App and app client management
    /// </summary>
    public static class App
    {
        /// <summary>Read apps and their clients</summary>
        public const string View = "tenant-service:apps:view";
        /// <summary>Create</summary>
        public const string Create = "tenant-service:apps:create";
        /// <summary>Change</summary>
        public const string Update = "tenant-service:apps:update";
        /// <summary>Create client keys</summary>
        public const string CreateClient = "tenant-service:apps:create-client";
        /// <summary>Revoke client keys</summary>
        public const string RevokeClient = "tenant-service:apps:revoke-client";
    }

    /// <summary>
    /// Events that kept failing
    /// </summary>
    public static class DeadLetter
    {
        /// <summary>Read events that kept failing</summary>
        public const string View = "tenant-service:dead-letters:view";
        /// <summary>Run failed events again</summary>
        public const string Retry = "tenant-service:dead-letters:retry";
    }
}
