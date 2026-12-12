namespace NovaCore.Tenancy.Domain.Entities.Bootstrap;

/// <summary>
/// Aggregate that holds settings and bootstrap content for the front end, with a revision for refreshing.
/// </summary>
/// <typeparam name="TResource">Content of one language</typeparam>
public abstract class BootstrapOwner<TResource> : AggregateRoot<Guid>, IAuditable
    where TResource : ResourceBase
{
    /// <summary>Counter raised by every change of settings or content.</summary>
    public int Revision { get; protected set; }
    /// <summary>Settings of this level.</summary>
    public AppMetadata Metadata { get; protected set; } = new();
    /// <summary>Bootstrap content per language.</summary>
    public ICollection<TResource> Resources { get; protected set; } = [];

    /// <summary>
    /// Replaces the settings.
    /// </summary>
    /// <param name="metadata">New settings</param>
    public void SetMetadata(AppMetadata metadata)
    {
        metadata.Validate();

        Metadata = metadata;
        Revision++;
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

        if (existing is null)
        {
            var created = NewResource(languageCode);
            created.UpdateContent(configurationJson, dictionaryJson);
            Resources.Add(created);
        }
        else
        {
            existing.UpdateContent(configurationJson, dictionaryJson);
        }

        Revision++;
    }

    /// <summary>
    /// Changes the parts of a language that are given and keeps the others.
    /// </summary>
    /// <param name="languageCode">Language</param>
    /// <param name="configurationJson">New configuration; null keeps the current one</param>
    /// <param name="dictionaryJson">New dictionary; null keeps the current one</param>
    public void PatchResource(
        LanguageCode? languageCode,
        string? configurationJson,
        string? dictionaryJson)
    {
        var current = Resources.FirstOrDefault(r => r.LanguageCode == languageCode);

        SetResource(
            languageCode,
            configurationJson ?? current?.ConfigurationJson ?? "{}",
            dictionaryJson ?? current?.DictionaryJson ?? "{}");
    }

    /// <summary>
    /// Removes the content of a language.
    /// </summary>
    /// <param name="languageCode">Language</param>
    public void RemoveResource(LanguageCode? languageCode)
    {
        var resource = Resources.FirstOrDefault(r => r.LanguageCode == languageCode);
        if (resource is null) return;

        Resources.Remove(resource);
        Revision++;
    }

    /// <summary>
    /// Creates an empty resource of this owner.
    /// </summary>
    /// <param name="languageCode">Language</param>
    /// <returns>The resource</returns>
    protected abstract TResource NewResource(LanguageCode? languageCode);
}
