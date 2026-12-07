namespace NovaCore.Tenancy.Domain.Entities.TenantApps;

/// <summary>
/// A tenant's right to use an app, with its per-app configuration.
/// </summary>
public sealed class TenantApp : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Owning tenant.</summary>
    public Guid TenantId { get; private set; }
    /// <summary>Granted app.</summary>
    public Guid AppId { get; private set; }
    /// <summary>Access state.</summary>
    public TenantAppStatus Status { get; private set; }
    /// <summary>End of access; null means no end.</summary>
    public DateTime? ExpiresAt { get; private set; }
    /// <summary>App settings of this tenant, as JSON.</summary>
    public string SettingsJson { get; private set; } = "{}";
    /// <summary>Bootstrap content per language.</summary>
    public ICollection<TenantAppResource> Resources { get; private set; } = [];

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

    #endregion

    // ============================================================================
    // Configuration
    // Settings and bootstrap content the app reads for this tenant.
    // ============================================================================
    #region Configuration

    /// <summary>
    /// Replaces the app settings.
    /// </summary>
    /// <param name="settingsJson">Settings as JSON</param>
    public void UpdateSettings(string settingsJson)
    {
        Guard.Json(settingsJson, "Settings");

        SettingsJson = settingsJson;
    }

    /// <summary>
    /// Adds or replaces the content of a language; null is the fallback.
    /// </summary>
    /// <param name="languageCode">Language</param>
    /// <param name="configurationJson">Configuration as JSON</param>
    /// <param name="dictionaryJson">Dictionary as JSON</param>
    public void SetResource(
        LanguageCode? languageCode,
        string configurationJson,
        string dictionaryJson)
    {
        var existing = Resources.FirstOrDefault(r => r.LanguageCode == languageCode);
        if (existing is not null)
        {
            existing.UpdateContent(configurationJson, dictionaryJson);
            return;
        }

        Resources.Add(TenantAppResource.Create(
            Id,
            languageCode,
            configurationJson,
            dictionaryJson));
    }

    /// <summary>
    /// Removes the content of a language.
    /// </summary>
    /// <param name="languageCode">Language</param>
    public void RemoveResource(LanguageCode? languageCode)
    {
        var resource = Resources.FirstOrDefault(r => r.LanguageCode == languageCode);
        if (resource is not null) Resources.Remove(resource);
    }

    #endregion
}
