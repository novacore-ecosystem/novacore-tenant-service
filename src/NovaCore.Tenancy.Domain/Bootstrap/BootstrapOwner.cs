using System.Text.Json.Nodes;

namespace NovaCore.Tenancy.Domain.Bootstrap;

/// <summary>
/// Aggregate that holds settings and bootstrap content for the front end, with a revision for refreshing
/// </summary>
/// <typeparam name="TResource">Content of one language</typeparam>
public abstract class BootstrapOwner<TResource> : AggregateRoot<Guid>, IAuditable
    where TResource : ResourceBase
{
    /// <summary>Counter raised by every change of settings or content</summary>
    public int Revision { get; protected set; }
    /// <summary>Settings of this level</summary>
    public AppMetadata Metadata { get; protected set; } = new();
    /// <summary>Bootstrap content per language</summary>
    public ICollection<TResource> Resources { get; protected set; } = [];

    /// <summary>
    /// Replaces the settings
    /// </summary>
    /// <param name="metadata">New settings</param>
    public void SetMetadata(AppMetadata metadata)
    {
        metadata.Validate();

        Metadata = metadata;
        Revision++;
    }

    /// <summary>
    /// Adds or replaces the content of a language; null is the fallback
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
    /// Changes the parts of a language that are given and keeps the others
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
    /// Changes the given registration properties and keeps the others
    /// </summary>
    /// <param name="patch">Registration settings holding only the properties to change</param>
    public void PatchRegistration(RegistrationSettings patch)
        => SetMetadata(Metadata.WithRegistration(patch));

    /// <summary>
    /// Removes the registration group so the level above decides again
    /// </summary>
    public void ResetRegistration()
        => SetMetadata(Metadata.Without(AppMetadata.RegistrationKey));

    /// <summary>
    /// Changes the given language properties and keeps the others
    /// </summary>
    /// <param name="patch">Language settings holding only the properties to change</param>
    public void PatchLanguage(LanguageSettings patch)
        => SetMetadata(Metadata.WithLanguage(patch));

    /// <summary>
    /// Removes the language group so the level above decides again
    /// </summary>
    public void ResetLanguage()
        => SetMetadata(Metadata.Without(AppMetadata.LanguageKey));

    /// <summary>
    /// Merges partial content into a language; a null value in a patch removes its key
    /// </summary>
    /// <param name="languageCode">Language</param>
    /// <param name="configurationPatch">Partial configuration; null leaves it as it is</param>
    /// <param name="dictionaryPatch">Partial dictionary; null leaves it as it is</param>
    public void MergeResource(
        LanguageCode? languageCode,
        JsonObject? configurationPatch,
        JsonObject? dictionaryPatch)
    {
        var current = Resources.FirstOrDefault(r => r.LanguageCode == languageCode);

        SetResource(
            languageCode,
            Merge(current?.ConfigurationJson, configurationPatch),
            Merge(current?.DictionaryJson, dictionaryPatch));
    }

    /// <summary>
    /// Removes the content of a language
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
    /// Applies a patch over stored JSON text
    /// </summary>
    /// <param name="stored">Stored JSON text; null is an empty object</param>
    /// <param name="patch">Partial object; null changes nothing</param>
    /// <returns>The merged JSON text</returns>
    private static string Merge(
        string? stored,
        JsonObject? patch)
    {
        var target = JsonNode.Parse(stored ?? "{}") as JsonObject ?? [];
        if (patch is not null)
            JsonMergePatch.Apply(
                target,
                patch,
                NullPatchMode.Remove);

        return target.ToJsonString();
    }

    /// <summary>
    /// Creates an empty resource of this owner
    /// </summary>
    /// <param name="languageCode">Language</param>
    /// <returns>The resource</returns>
    protected abstract TResource NewResource(LanguageCode? languageCode);
}
