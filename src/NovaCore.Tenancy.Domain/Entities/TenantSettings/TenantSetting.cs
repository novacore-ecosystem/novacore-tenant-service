using NovaCore.BuildingBlock.Domain.Attributes;

namespace NovaCore.Tenancy.Domain.Entities.TenantSettings;

/// <summary>
/// Key/value configuration of a tenant, optionally for one service.
/// </summary>
public sealed class TenantSetting : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Owning tenant.</summary>
    public Guid TenantId { get; private set; }
    /// <summary>Target service; null applies to all services.</summary>
    public Guid? ServiceId { get; private set; }
    /// <summary>Setting key.</summary>
    public SettingKey Key { get; private set; } = null!;
    /// <summary>Plain value, or cipher text when secret.</summary>
    [AuditIgnore]
    public string Value { get; private set; } = string.Empty;
    /// <summary>Whether the value is encrypted.</summary>
    public bool IsSecret { get; private set; }

    private TenantSetting()
    {
    }

    /// <summary>
    /// Creates a setting.
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="serviceId">Service id</param>
    /// <param name="key">Setting key</param>
    /// <param name="value">Plain value or cipher text</param>
    /// <param name="isSecret">Is secret</param>
    /// <returns>The setting</returns>
    public static TenantSetting Create(
        Guid tenantId,
        Guid? serviceId,
        SettingKey key,
        string value,
        bool isSecret)
    {
        Guard.NotEmpty(tenantId, "Tenant id");

        var setting = new TenantSetting
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            ServiceId = serviceId,
            Key = key,
        };
        setting.ChangeValue(value, isSecret);

        return setting;
    }

    // ============================================================================
    // Value
    // Content of the setting; its identity (tenant, service, key) is fixed.
    // ============================================================================
    #region Value

    /// <summary>
    /// Replaces the value.
    /// </summary>
    /// <param name="value">Plain value or cipher text</param>
    /// <param name="isSecret">Is secret</param>
    public void ChangeValue(
        string value,
        bool isSecret)
    {
        ArgumentNullException.ThrowIfNull(value);

        Value = value;
        IsSecret = isSecret;
    }

    #endregion
}
