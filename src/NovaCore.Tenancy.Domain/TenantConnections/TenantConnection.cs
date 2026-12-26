using NovaCore.BuildingBlock.Domain.Attributes;

namespace NovaCore.Tenancy.Domain.TenantConnections;

/// <summary>
/// Connection of one tenant for one service, overriding the default
/// </summary>
public sealed class TenantConnection : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest note allowed</summary>
    public const int MaxNoteLength = 500;

    /// <summary>Owning tenant</summary>
    public Guid TenantId { get; private set; }
    /// <summary>Consuming service</summary>
    public Guid ServiceId { get; private set; }
    /// <summary>Connection name</summary>
    public ConnectionName Name { get; private set; } = null!;
    /// <summary>Target technology</summary>
    public DataProvider Provider { get; private set; }
    /// <summary>Encrypted connection string</summary>
    [AuditIgnore]
    public EncryptedValue Value { get; private set; } = null!;

    /// <summary>Free text the operator keeps about the connection</summary>
    public string? Note { get; private set; }

    /// <summary>Outcome of the last connection test, null when never tested</summary>
    public ConnectionCheckStatus? LastCheckStatus { get; private set; }
    /// <summary>When the connection was last tested</summary>
    public DateTime? LastCheckedAt { get; private set; }
    /// <summary>Short reason of the last failed test</summary>
    public string? LastCheckError { get; private set; }

    private TenantConnection()
    {
    }

    /// <summary>
    /// Creates a connection
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="serviceId">Service id</param>
    /// <param name="name">Connection name</param>
    /// <param name="provider">Data provider</param>
    /// <param name="value">Encrypted connection string</param>
    /// <returns>The connection</returns>
    public static TenantConnection Create(
        Guid tenantId,
        Guid serviceId,
        ConnectionName name,
        DataProvider provider,
        EncryptedValue value)
    {
        Guard.NotEmpty(tenantId, "Tenant id");
        Guard.NotEmpty(serviceId, "Service id");

        return new TenantConnection
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            ServiceId = serviceId,
            Name = name,
            Provider = provider,
            Value = value,
        };
    }

    // ============================================================================
    // Target
    // Where the connection points; its identity (tenant, service, name) is fixed.
    // ============================================================================
    #region Target

    /// <summary>
    /// Points the connection elsewhere
    /// </summary>
    /// <param name="provider">Data provider</param>
    /// <param name="value">Encrypted connection string</param>
    public void Repoint(
        DataProvider provider,
        EncryptedValue value)
    {
        Provider = provider;
        Value = value;
        LastCheckStatus = null;
        LastCheckedAt = null;
        LastCheckError = null;
    }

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
    // Check
    // Result of testing the target; a repoint clears it.
    // ============================================================================
    #region Check

    /// <summary>
    /// Records the outcome of a connection test
    /// </summary>
    /// <param name="status">Outcome</param>
    /// <param name="checkedAt">When the test ran</param>
    /// <param name="error">Short reason when it failed</param>
    public void RecordCheck(
        ConnectionCheckStatus status,
        DateTime checkedAt,
        string? error)
    {
        LastCheckStatus = status;
        LastCheckedAt = checkedAt;
        LastCheckError = status == ConnectionCheckStatus.Failed ? error : null;
    }

    #endregion
}
