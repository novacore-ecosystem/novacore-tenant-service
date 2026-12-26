namespace NovaCore.Tenancy.Domain.Tenants;

/// <summary>
/// Top-level owner of data and apps
/// </summary>
public sealed class Tenant : AggregateRoot<Guid>, IAuditable, ISoftDeleteEntity
{
    /// <summary>Stable key used in database names and requests</summary>
    public TenantCode Code { get; private set; } = null!;
    /// <summary>Display name</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Logo address</summary>
    public string? LogoUrl { get; private set; }
    /// <summary>Favicon address</summary>
    public string? FaviconUrl { get; private set; }
    /// <summary>Lifecycle state</summary>
    public TenantStatus Status { get; private set; }
    /// <summary>Configuration version, raised on every change consumers must see</summary>
    public int Version { get; private set; }
    /// <summary>Whether the tenant is soft deleted</summary>
    public bool IsDeleted { get; private set; }
    /// <summary>When the tenant was deleted</summary>
    public DateTime? DeletedAt { get; private set; }
    /// <summary>Whether grants inside this tenant are limited to the permission scope</summary>
    public bool PermissionBoundaryEnabled { get; private set; }
    /// <summary>Permission keys the tenant may grant to its users</summary>
    public string[] PermissionKeys { get; private set; } = [];

    private Tenant()
    {
    }

    /// <summary>
    /// Creates an active tenant
    /// </summary>
    /// <param name="code">Tenant code</param>
    /// <param name="name">Display name</param>
    /// <param name="logoUrl">Logo address</param>
    /// <param name="faviconUrl">Favicon address</param>
    /// <returns>The tenant</returns>
    public static Tenant Create(
        TenantCode code,
        string name,
        string? logoUrl = null,
        string? faviconUrl = null)
    {
        Guard.NotEmpty(name, "Tenant name");

        return new Tenant
        {
            Id = Guid.CreateVersion7(),
            Code = code,
            Name = name,
            LogoUrl = logoUrl,
            FaviconUrl = faviconUrl,
            Status = TenantStatus.Active,
            Version = 1,
        };
    }

    // ============================================================================
    // Profile
    // Name and branding. The code never changes because data is keyed by it.
    // ============================================================================
    #region Profile

    /// <summary>
    /// Changes name and branding
    /// </summary>
    /// <param name="name">Display name</param>
    /// <param name="logoUrl">Logo address</param>
    /// <param name="faviconUrl">Favicon address</param>
    public void UpdateProfile(
        string name,
        string? logoUrl,
        string? faviconUrl)
    {
        Guard.NotEmpty(name, "Tenant name");

        Name = name;
        LogoUrl = logoUrl;
        FaviconUrl = faviconUrl;
        IncrementVersion();
    }

    #endregion

    // ============================================================================
    // Permission scope
    // The ceiling of permissions the tenant may delegate, and whether it is enforced.
    // ============================================================================
    #region Permission scope

    /// <summary>
    /// Adds and removes permission keys in the scope
    /// </summary>
    /// <param name="grant">Keys to add</param>
    /// <param name="revoke">Keys to remove</param>
    public void ChangePermissionScope(
        IEnumerable<string> grant,
        IEnumerable<string> revoke)
    {
        var changed = PermissionKeys
            .Except(revoke)
            .Union(grant)
            .Order()
            .ToArray();
        if (changed.SequenceEqual(PermissionKeys)) return;

        PermissionKeys = changed;
        IncrementVersion();
    }

    /// <summary>
    /// Turns enforcement of the permission scope on or off
    /// </summary>
    /// <param name="enabled">Is enabled</param>
    public void SetPermissionBoundary(bool enabled)
    {
        if (PermissionBoundaryEnabled == enabled) return;

        PermissionBoundaryEnabled = enabled;
        IncrementVersion();
    }

    #endregion

    // ============================================================================
    // Lifecycle
    // Status transitions, soft delete and the configuration version.
    // ============================================================================
    #region Lifecycle

    /// <summary>
    /// Allows the tenant to serve requests
    /// </summary>
    public void Activate() => ChangeStatus(TenantStatus.Active);

    /// <summary>
    /// Blocks the tenant temporarily
    /// </summary>
    public void Suspend() => ChangeStatus(TenantStatus.Suspended);

    /// <summary>
    /// Turns the tenant off
    /// </summary>
    public void Disable() => ChangeStatus(TenantStatus.Disabled);

    /// <summary>
    /// Signals that the tenant configuration changed
    /// </summary>
    public void IncrementVersion() => Version++;

    /// <summary>
    /// Soft deletes the tenant
    /// </summary>
    public void MarkDeleted()
    {
        if (IsDeleted) return;

        Status = TenantStatus.Disabled;
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        IncrementVersion();
    }

    /// <summary>
    /// Moves to another status
    /// </summary>
    /// <param name="status">New status</param>
    private void ChangeStatus(TenantStatus status)
    {
        if (IsDeleted)
            throw ExceptionFactory.InvalidState("A deleted tenant cannot change status.");

        if (Status == status) return;

        Status = status;
        IncrementVersion();
    }

    #endregion
}
