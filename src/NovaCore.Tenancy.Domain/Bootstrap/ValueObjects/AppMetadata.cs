using NovaCore.BuildingBlock.Domain.Metadata;

namespace NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

/// <summary>
/// Settings of an app at one level; a key that was never set means the level above decides
/// </summary>
public sealed class AppMetadata : MetadataBase
{
    /// <summary>Key of the registration group</summary>
    public const string RegistrationKey = "registration";
    /// <summary>Key of the language group</summary>
    public const string LanguageKey = "language";

    /// <summary>How accounts are created</summary>
    [Metadata(RegistrationKey)]
    public RegistrationSettings? Registration { get => Get<RegistrationSettings>(); set => Set(value); }

    /// <summary>Language rules</summary>
    [Metadata(LanguageKey)]
    public LanguageSettings? Language { get => Get<LanguageSettings>(); set => Set(value); }

    /// <summary>
    /// Copies the settings with the given registration properties changed
    /// </summary>
    /// <param name="patch">Registration settings holding only the properties to change</param>
    /// <returns>The new settings</returns>
    public AppMetadata WithRegistration(RegistrationSettings patch)
    {
        var copy = FromJson<AppMetadata>(ToJson());
        copy.Registration = SettingsPatch.Merge(Registration, patch);

        return copy;
    }

    /// <summary>
    /// Copies the settings with the given language properties changed
    /// </summary>
    /// <param name="patch">Language settings holding only the properties to change</param>
    /// <returns>The new settings</returns>
    public AppMetadata WithLanguage(LanguageSettings patch)
    {
        var copy = FromJson<AppMetadata>(ToJson());
        copy.Language = SettingsPatch.Merge(Language, patch);

        return copy;
    }

    /// <summary>
    /// Copies the settings without a group, so the level above decides again
    /// </summary>
    /// <param name="key">Key of the group</param>
    /// <returns>The new settings</returns>
    public AppMetadata Without(string key)
    {
        var values = new Dictionary<string, object?>(ToDictionary());
        values.Remove(key);

        return Create<AppMetadata>(values);
    }
}
