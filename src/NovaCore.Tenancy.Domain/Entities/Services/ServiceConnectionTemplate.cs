using NovaCore.BuildingBlock.Domain.Attributes;

namespace NovaCore.Tenancy.Domain.Entities.Services;

/// <summary>
/// Default connection of a service, with tenant placeholders.
/// </summary>
public sealed class ServiceConnectionTemplate : BaseEntity<Guid>, IAuditable
{
    /// <summary>Owning service.</summary>
    public Guid ServiceId { get; private set; }
    /// <summary>Connection name.</summary>
    public ConnectionName Name { get; private set; } = null!;
    /// <summary>Target technology.</summary>
    public DataProvider Provider { get; private set; }
    /// <summary>Encrypted template.</summary>
    [AuditIgnore]
    public EncryptedValue Template { get; private set; } = null!;

    private ServiceConnectionTemplate()
    {
    }

    /// <summary>
    /// Creates a template.
    /// </summary>
    /// <param name="serviceId">Service id</param>
    /// <param name="name">Connection name</param>
    /// <param name="provider">Data provider</param>
    /// <param name="template">Encrypted template</param>
    /// <returns>The template</returns>
    internal static ServiceConnectionTemplate Create(
        Guid serviceId,
        ConnectionName name,
        DataProvider provider,
        EncryptedValue template)
    {
        return new ServiceConnectionTemplate
        {
            Id = Guid.CreateVersion7(),
            ServiceId = serviceId,
            Name = name,
            Provider = provider,
            Template = template,
        };
    }

    /// <summary>
    /// Replaces the target.
    /// </summary>
    /// <param name="provider">Data provider</param>
    /// <param name="template">Encrypted template</param>
    internal void Update(
        DataProvider provider,
        EncryptedValue template)
    {
        Provider = provider;
        Template = template;
    }
}
