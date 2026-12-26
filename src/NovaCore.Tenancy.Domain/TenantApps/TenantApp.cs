namespace NovaCore.Tenancy.Domain.TenantApps;

/// <summary>
/// A tenant's right to use an app, with its per-app configuration
/// </summary>
public sealed class TenantApp : BootstrapOwner<TenantAppResource>
{
    /// <summary>Longest note allowed</summary>
    public const int MaxNoteLength = 500;

    /// <summary>Owning tenant</summary>
    public Guid TenantId { get; private set; }
    /// <summary>Granted app</summary>
    public Guid AppId { get; private set; }
    /// <summary>Access state</summary>
    public TenantAppStatus Status { get; private set; }
    /// <summary>End of access; null means no end</summary>
    public DateTime? ExpiresAt { get; private set; }
    /// <summary>Whether grants inside this tenant on this app are limited to the permission scope</summary>
    public bool PermissionBoundaryEnabled { get; private set; }
    /// <summary>Permission keys the tenant may grant to its users on this app</summary>
    public string[] PermissionKeys { get; private set; } = [];
    /// <summary>Counter raised whenever the permission scope changes</summary>
    public int PermissionVersion { get; private set; }
    /// <summary>Free text the operator keeps about the grant</summary>
    public string? Note { get; private set; }

    private TenantApp()
    {
    }

    /// <summary>
    /// Grants an app to a tenant
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id</param>
    /// <param name="expiresAt">End of access</param>
    /// <returns>The grant</returns>
    public static TenantApp Grant(
        Guid tenantId,
        Guid appId,
        DateTime? expiresAt = null)
    {
        Guard.NotEmpty(tenantId, "Tenant id");
        Guard.NotEmpty(appId, "App id");

        return new TenantApp
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            AppId = appId,
            Status = TenantAppStatus.Active,
            ExpiresAt = expiresAt,
        };
    }

    // ============================================================================
    // Note
    // Operator text about the grant; not served configuration, so the revision stays.
    // ============================================================================
    #region Note

    /// <summary>
    /// Sets the note; blank text clears it
    /// </summary>
    /// <param name="note">Note text</param>
    public void ChangeNote(string? note)
    {
        var trimmed = Guard.MaxLength(note?.Trim() ?? string.Empty, MaxNoteLength, "Note");

        Note = trimmed.Length == 0 ? null : trimmed;
    }

    #endregion

    // ============================================================================
    // Access
    // Whether and until when the tenant may use the app.
    // ============================================================================
    #region Access

    /// <summary>
    /// Whether the app can be used at a given moment
    /// </summary>
    /// <param name="now">Moment to check</param>
    /// <returns>True when active and not expired</returns>
    public bool IsUsable(DateTime now)
        => Status == TenantAppStatus.Active && (ExpiresAt is null || ExpiresAt > now);

    /// <summary>
    /// Restores access
    /// </summary>
    public void Activate() => Status = TenantAppStatus.Active;

    /// <summary>
    /// Blocks access temporarily
    /// </summary>
    public void Suspend()
    {
        if (Status == TenantAppStatus.Revoked)
            throw ExceptionFactory.InvalidState("A revoked app cannot be suspended.");

        Status = TenantAppStatus.Suspended;
    }

    /// <summary>
    /// Withdraws access
    /// </summary>
    public void Revoke() => Status = TenantAppStatus.Revoked;

    /// <summary>
    /// Changes the end of access
    /// </summary>
    /// <param name="expiresAt">End of access</param>
    public void Renew(DateTime? expiresAt) => ExpiresAt = expiresAt;

    /// <summary>
    /// Moves the grant to a state and sets the end of access
    /// </summary>
    /// <param name="status">Requested state</param>
    /// <param name="expiresAt">End of access</param>
    public void ChangeStatus(
        TenantAppStatus status,
        DateTime? expiresAt)
    {
        Renew(expiresAt);

        switch (status)
        {
            case TenantAppStatus.Active:
                Activate();
                break;
            case TenantAppStatus.Suspended:
                Suspend();
                break;
            case TenantAppStatus.Revoked:
                Revoke();
                break;
        }
    }

    #endregion

    // ============================================================================
    // Permission scope
    // The ceiling of permissions the tenant may delegate on this app, and whether it is enforced.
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
        PermissionVersion++;
    }

    /// <summary>
    /// Turns enforcement of the permission scope on or off
    /// </summary>
    /// <param name="enabled">Is enabled</param>
    public void SetPermissionBoundary(bool enabled)
    {
        if (PermissionBoundaryEnabled == enabled) return;

        PermissionBoundaryEnabled = enabled;
        PermissionVersion++;
    }

    #endregion

    protected override TenantAppResource NewResource(LanguageCode? languageCode)
        => TenantAppResource.For(Id, languageCode);
}
