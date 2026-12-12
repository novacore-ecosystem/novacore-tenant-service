namespace NovaCore.Tenancy.Domain.Entities.TenantApps;

/// <summary>
/// A tenant's right to use an app, with its per-app configuration.
/// </summary>
public sealed class TenantApp : BootstrapOwner<TenantAppResource>
{
    /// <summary>Owning tenant.</summary>
    public Guid TenantId { get; private set; }
    /// <summary>Granted app.</summary>
    public Guid AppId { get; private set; }
    /// <summary>Access state.</summary>
    public TenantAppStatus Status { get; private set; }
    /// <summary>End of access; null means no end.</summary>
    public DateTime? ExpiresAt { get; private set; }

    private TenantApp()
    {
    }

    /// <summary>
    /// Grants an app to a tenant.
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
    // Access
    // Whether and until when the tenant may use the app.
    // ============================================================================
    #region Access

    /// <summary>
    /// Whether the app can be used at a given moment.
    /// </summary>
    /// <param name="now">Moment to check</param>
    /// <returns>True when active and not expired</returns>
    public bool IsUsable(DateTime now)
        => Status == TenantAppStatus.Active && (ExpiresAt is null || ExpiresAt > now);

    /// <summary>
    /// Restores access.
    /// </summary>
    public void Activate() => Status = TenantAppStatus.Active;

    /// <summary>
    /// Blocks access temporarily.
    /// </summary>
    public void Suspend()
    {
        if (Status == TenantAppStatus.Revoked)
            throw ExceptionFactory.InvalidState("A revoked app cannot be suspended.");

        Status = TenantAppStatus.Suspended;
    }

    /// <summary>
    /// Withdraws access.
    /// </summary>
    public void Revoke() => Status = TenantAppStatus.Revoked;

    /// <summary>
    /// Changes the end of access.
    /// </summary>
    /// <param name="expiresAt">End of access</param>
    public void Renew(DateTime? expiresAt) => ExpiresAt = expiresAt;

    /// <summary>
    /// Moves the grant to a state and sets the end of access.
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

    protected override TenantAppResource NewResource(LanguageCode? languageCode)
        => TenantAppResource.For(Id, languageCode);
}
