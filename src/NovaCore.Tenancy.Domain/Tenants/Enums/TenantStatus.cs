namespace NovaCore.Tenancy.Domain.Tenants.Enums;

/// <summary>
/// Lifecycle state of a tenant
/// </summary>
public enum TenantStatus : byte
{
    /// <summary>Serving requests</summary>
    Active = 0,
    /// <summary>Temporarily blocked</summary>
    Suspended = 1,
    /// <summary>Turned off</summary>
    Disabled = 2,
}
