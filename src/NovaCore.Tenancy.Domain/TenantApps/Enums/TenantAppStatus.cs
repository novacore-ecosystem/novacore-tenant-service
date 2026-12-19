namespace NovaCore.Tenancy.Domain.TenantApps.Enums;

/// <summary>
/// State of a tenant's access to an app
/// </summary>
public enum TenantAppStatus : byte
{
    /// <summary>Usable</summary>
    Active = 0,
    /// <summary>Temporarily blocked</summary>
    Suspended = 1,
    /// <summary>Access withdrawn</summary>
    Revoked = 2,
}
