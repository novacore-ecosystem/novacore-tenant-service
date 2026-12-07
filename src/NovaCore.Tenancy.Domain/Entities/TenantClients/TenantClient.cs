namespace NovaCore.Tenancy.Domain.Entities.TenantClients;

/// <summary>
/// Public identity of a caller, bound to a tenant and optionally an app.
/// </summary>
public sealed class TenantClient : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Tenant of the client; null is the root client.</summary>
    public Guid? TenantId { get; private set; }
    /// <summary>App of the client, when it belongs to one.</summary>
    public Guid? AppId { get; private set; }
    /// <summary>Display name.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Key the client presents.</summary>
    public ClientPublicKey PublicKey { get; private set; } = null!;
    /// <summary>Key state.</summary>
    public TenantClientStatus Status { get; private set; }
    /// <summary>End of validity.</summary>
    public DateTime? ExpiresAt { get; private set; }
    /// <summary>When the key was revoked.</summary>
    public DateTime? RevokedAt { get; private set; }
    /// <summary>Why the key was revoked.</summary>
    public ClientRevocationReason? RevokedReason { get; private set; }

    private TenantClient()
    {
    }

    /// <summary>
    /// Issues a client key.
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id</param>
    /// <param name="name">Display name</param>
    /// <param name="expiresAt">End of validity</param>
    /// <returns>The client</returns>
    public static TenantClient Create(
        Guid? tenantId,
        Guid? appId,
        string name,
        DateTime? expiresAt = null)
    {
        Guard.NotEmpty(name, "Client name");

        if (tenantId == Guid.Empty || appId == Guid.Empty)
            throw ExceptionFactory.RequiredField("Use null instead of an empty id.");

        return new TenantClient
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            AppId = appId,
            Name = name,
            PublicKey = ClientPublicKey.Generate(),
            Status = TenantClientStatus.Active,
            ExpiresAt = expiresAt,
        };
    }

    // ============================================================================
    // Lifecycle
    // Validity of the key; a key is replaced, never reactivated.
    // ============================================================================
    #region Lifecycle

    /// <summary>
    /// Whether the key is accepted at a given moment.
    /// </summary>
    /// <param name="now">Moment to check</param>
    /// <returns>True when active and not expired</returns>
    public bool IsUsable(DateTime now)
        => Status == TenantClientStatus.Active && (ExpiresAt is null || ExpiresAt > now);

    /// <summary>
    /// Revokes an active key.
    /// </summary>
    /// <param name="reason">Reason</param>
    public void Revoke(ClientRevocationReason reason)
    {
        if (Status != TenantClientStatus.Active) return;

        Status = TenantClientStatus.Revoked;
        RevokedAt = DateTime.UtcNow;
        RevokedReason = reason;
    }

    /// <summary>
    /// Marks an active key as expired.
    /// </summary>
    public void MarkExpired()
    {
        if (Status == TenantClientStatus.Active) Status = TenantClientStatus.Expired;
    }

    #endregion
}
