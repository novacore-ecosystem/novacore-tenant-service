namespace NovaCore.Tenancy.Domain.Entities.Apps;

/// <summary>
/// Front-end application of the ecosystem, shared by all tenants.
/// </summary>
public sealed class App : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Stable identifier of the app.</summary>
    public AppCode Code { get; private set; } = null!;
    /// <summary>Default display name.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>What the app is for.</summary>
    public string? Description { get; private set; }
    /// <summary>Whether tenants can use the app.</summary>
    public bool IsActive { get; private set; }
    /// <summary>Settings shared by every tenant.</summary>
    public AppMetadata Metadata { get; private set; } = new();
    /// <summary>Localized names.</summary>
    public ICollection<AppTranslation> Translations { get; private set; } = [];

    private App()
    {
    }

    /// <summary>
    /// Creates an active app.
    /// </summary>
    /// <param name="code">App code</param>
    /// <param name="name">Display name</param>
    /// <param name="description">Description</param>
    /// <returns>The app</returns>
    public static App Create(
        AppCode code,
        string name,
        string? description = null)
    {
        Guard.NotEmpty(name, "App name");

        return new App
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
        Guard.NotEmpty(name, "App name");

        Name = name;
        Description = description;
    }

    /// <summary>
    /// Replaces the settings.
    /// </summary>
    /// <param name="metadata">New settings</param>
    public void SetMetadata(AppMetadata metadata)
    {
        metadata.Validate();

        Metadata = metadata;
    }

    /// <summary>
    /// Makes the app available.
    /// </summary>
    public void Activate() => IsActive = true;

    /// <summary>
    /// Makes the app unavailable.
    /// </summary>
    public void Deactivate() => IsActive = false;

    #endregion

    // ============================================================================
    // Translations
    // One localized name per language.
    // ============================================================================
    #region Translations

    /// <summary>
    /// Adds or replaces a translation.
    /// </summary>
    /// <param name="languageCode">Language</param>
    /// <param name="displayName">Localized name</param>
    /// <param name="description">Localized description</param>
    public void Translate(
        LanguageCode languageCode,
        string displayName,
        string? description = null)
    {
        var existing = Translations.FirstOrDefault(t => t.LanguageCode == languageCode);
        if (existing is not null)
        {
            existing.UpdateContent(displayName, description);
            return;
        }

        Translations.Add(AppTranslation.Create(
            Id,
            languageCode,
            displayName,
            description));
    }

    /// <summary>
    /// Removes a translation.
    /// </summary>
    /// <param name="languageCode">Language</param>
    public void RemoveTranslation(LanguageCode languageCode)
    {
        var translation = Translations.FirstOrDefault(t => t.LanguageCode == languageCode);
        if (translation is not null) Translations.Remove(translation);
    }

    #endregion
}
