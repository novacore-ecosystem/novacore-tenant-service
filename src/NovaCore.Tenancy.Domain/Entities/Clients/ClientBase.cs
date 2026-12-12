namespace NovaCore.Tenancy.Domain.Entities.Clients;

/// <summary>
/// Public identity of a caller: a key with a lifetime.
/// </summary>
public abstract class ClientBase : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Display name.</summary>
    public string Name { get; protected set; } = string.Empty;
    /// <summary>Key the client presents.</summary>
    public ClientPublicKey PublicKey { get; protected set; } = null!;
    /// <summary>Settings of this client.</summary>
    public AppMetadata Metadata { get; protected set; } = new();
    /// <summary>Key state.</summary>
    public ClientStatus Status { get; protected set; }
    /// <summary>End of validity.</summary>
    public DateTime? ExpiresAt { get; protected set; }
    /// <summary>When the key was revoked.</summary>
    public DateTime? RevokedAt { get; protected set; }
    /// <summary>Why the key was revoked.</summary>
    public ClientRevocationReason? RevokedReason { get; protected set; }

    /// <summary>
    /// Whether the key is accepted at a given moment.
    /// </summary>
    /// <param name="now">Moment to check</param>
    /// <returns>True when active and not expired</returns>
    public bool IsUsable(DateTime now)
        => Status == ClientStatus.Active && (ExpiresAt is null || ExpiresAt > now);

    /// <summary>
    /// Revokes an active key; a key is replaced, never reactivated.
    /// </summary>
    /// <param name="reason">Reason</param>
    public void Revoke(ClientRevocationReason reason)
    {
        if (Status != ClientStatus.Active) return;

        Status = ClientStatus.Revoked;
        RevokedAt = DateTime.UtcNow;
        RevokedReason = reason;
    }

    /// <summary>
    /// Replaces the settings.
    /// </summary>
    /// <param name="metadata">New settings</param>
    public void SetMetadata(AppMetadata metadata)
    {
        metadata.Validate();

        Metadata = metadata;
    }

    /// <summary>
    /// Marks an active key as expired.
    /// </summary>
    public void MarkExpired()
    {
        if (Status == ClientStatus.Active) Status = ClientStatus.Expired;
    }

    /// <summary>
    /// Fills the shared part of a new client.
    /// </summary>
    /// <param name="name">Display name</param>
    /// <param name="expiresAt">End of validity</param>
    protected void Issue(
        string name,
        DateTime? expiresAt)
    {
        Guard.NotEmpty(name, "Client name");

        Name = name;
        PublicKey = ClientPublicKey.Generate();
        Status = ClientStatus.Active;
        ExpiresAt = expiresAt;
    }
}
