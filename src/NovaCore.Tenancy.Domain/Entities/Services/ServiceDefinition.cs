namespace NovaCore.Tenancy.Domain.Entities.Services;

/// <summary>
/// Back-end service that consumes tenant configuration.
/// </summary>
public sealed class ServiceDefinition : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Stable identifier of the service.</summary>
    public ServiceCode Code { get; private set; } = null!;
    /// <summary>Display name.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>What the service does.</summary>
    public string? Description { get; private set; }
    /// <summary>Whether the service is in use.</summary>
    public bool IsActive { get; private set; }
    /// <summary>Connections used by tenants without their own.</summary>
    public ICollection<ServiceConnectionTemplate> ConnectionTemplates { get; private set; } = [];

    private ServiceDefinition()
    {
    }

    /// <summary>
    /// Registers a service.
    /// </summary>
    /// <param name="code">Service code</param>
    /// <param name="name">Display name</param>
    /// <param name="description">Description</param>
    /// <returns>The service</returns>
    public static ServiceDefinition Create(
        ServiceCode code,
        string name,
        string? description = null)
    {
        Guard.NotEmpty(name, "Service name");

        return new ServiceDefinition
        {
            Id = Guid.CreateVersion7(),
            Code = code,
            Name = name,
            Description = description,
            IsActive = true,
        };
    }

    // ============================================================================
    // Details & lifecycle
    // Naming and availability. The code never changes.
    // ============================================================================
    #region Details & lifecycle

    /// <summary>
    /// Changes name and description.
    /// </summary>
    /// <param name="name">Display name</param>
    /// <param name="description">Description</param>
    public void UpdateDetails(
        string name,
        string? description)
    {
        Guard.NotEmpty(name, "Service name");

        Name = name;
        Description = description;
    }

    /// <summary>
    /// Puts the service in use.
    /// </summary>
    public void Activate() => IsActive = true;

    /// <summary>
    /// Takes the service out of use.
    /// </summary>
    public void Deactivate() => IsActive = false;

    #endregion

    // ============================================================================
    // Connection templates
    // One default connection per name, shared by tenants through placeholders.
    // ============================================================================
    #region Connection templates

    /// <summary>
    /// Adds or replaces a default connection.
    /// </summary>
    /// <param name="name">Connection name</param>
    /// <param name="provider">Data provider</param>
    /// <param name="template">Encrypted template</param>
    public void SetConnectionTemplate(
        ConnectionName name,
        DataProvider provider,
        EncryptedValue template)
    {
        var existing = ConnectionTemplates.FirstOrDefault(t => t.Name == name);
        if (existing is not null)
        {
            existing.Update(provider, template);
            return;
        }

        ConnectionTemplates.Add(ServiceConnectionTemplate.Create(
            Id,
            name,
            provider,
            template));
    }

    /// <summary>
    /// Removes a default connection.
    /// </summary>
    /// <param name="name">Connection name</param>
    public void RemoveConnectionTemplate(ConnectionName name)
    {
        var template = ConnectionTemplates.FirstOrDefault(t => t.Name == name);
        if (template is not null) ConnectionTemplates.Remove(template);
    }

    #endregion
}
