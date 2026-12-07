using NovaCore.BuildingBlock.Domain.Attributes;

namespace NovaCore.Tenancy.Domain.Entities.TenantConnections;

/// <summary>
/// Connection of one tenant for one service, overriding the default.
/// </summary>
public sealed class TenantConnection : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Owning tenant.</summary>
    public Guid TenantId { get; private set; }
    /// <summary>Consuming service.</summary>
    public Guid ServiceId { get; private set; }
    /// <summary>Connection name.</summary>
    public ConnectionName Name { get; private set; } = null!;
    /// <summary>Target technology.</summary>
    public DataProvider Provider { get; private set; }
    /// <summary>Encrypted connection string.</summary>
    [AuditIgnore]
    public EncryptedValue Value { get; private set; } = null!;

    private TenantConnection()
    {
    }

    /// <summary>
    /// Creates a connection.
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
    /// Points the connection elsewhere.
    /// </summary>
    /// <param name="provider">Data provider</param>
    /// <param name="value">Encrypted connection string</param>
    public void Repoint(
        DataProvider provider,
        EncryptedValue value)
    {
        Provider = provider;
        Value = value;
    }

    #endregion
}
