namespace NovaCore.Tenancy.Domain.Entities.Bootstrap;

/// <summary>
/// Bootstrap content of an owner for one language.
/// </summary>
public abstract class ResourceBase : BaseEntity<Guid>, IAuditable
{
    /// <summary>Owner of the content.</summary>
    public Guid OwnerId { get; protected set; }
    /// <summary>Language; null is the fallback.</summary>
    public LanguageCode? LanguageCode { get; protected set; }
    /// <summary>Configuration as JSON.</summary>
    public string ConfigurationJson { get; protected set; } = "{}";
    /// <summary>Dictionary as JSON.</summary>
    public string DictionaryJson { get; protected set; } = "{}";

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

    /// <summary>
    /// Fills the shared part of a new resource.
    /// </summary>
    /// <param name="ownerId">Owner id</param>
    /// <param name="languageCode">Language</param>
    protected void Attach(
        Guid ownerId,
        LanguageCode? languageCode)
    {
        OwnerId = ownerId;
        LanguageCode = languageCode;
    }
}
