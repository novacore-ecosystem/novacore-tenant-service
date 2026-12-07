namespace NovaCore.Tenancy.Domain.Entities.TenantApps;

/// <summary>
/// Bootstrap content of a tenant app for one language.
/// </summary>
public sealed class TenantAppResource : BaseEntity<Guid>, IAuditable
{
    /// <summary>Owning tenant app.</summary>
    public Guid TenantAppId { get; private set; }
    /// <summary>Language; null is the fallback.</summary>
    public LanguageCode? LanguageCode { get; private set; }
    /// <summary>Configuration as JSON.</summary>
    public string ConfigurationJson { get; private set; } = "{}";
    /// <summary>Dictionary as JSON.</summary>
    public string DictionaryJson { get; private set; } = "{}";

    private TenantAppResource()
    {
    }

    /// <summary>
    /// Creates a resource.
    /// </summary>
    /// <param name="tenantAppId">Tenant app id</param>
    /// <param name="languageCode">Language</param>
    /// <param name="configurationJson">Configuration as JSON</param>
    /// <param name="dictionaryJson">Dictionary as JSON</param>
    /// <returns>The resource</returns>
    internal static TenantAppResource Create(
        Guid tenantAppId,
        LanguageCode? languageCode,
        string configurationJson,
        string dictionaryJson)
    {
        var resource = new TenantAppResource
        {
            Id = Guid.CreateVersion7(),
            TenantAppId = tenantAppId,
            LanguageCode = languageCode,
        };
        resource.UpdateContent(configurationJson, dictionaryJson);

        return resource;
    }

    /// <summary>
    /// Replaces the content.
    /// </summary>
    /// <param name="configurationJson">Configuration as JSON</param>
    /// <param name="dictionaryJson">Dictionary as JSON</param>
    internal void UpdateContent(
        string configurationJson,
        string dictionaryJson)
    {
        Guard.Json(configurationJson, "Configuration");
        Guard.Json(dictionaryJson, "Dictionary");

        ConfigurationJson = configurationJson;
        DictionaryJson = dictionaryJson;
    }
}
