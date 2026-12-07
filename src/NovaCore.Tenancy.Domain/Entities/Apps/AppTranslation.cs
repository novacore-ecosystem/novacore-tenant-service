namespace NovaCore.Tenancy.Domain.Entities.Apps;

/// <summary>
/// Localized name of an app.
/// </summary>
public sealed class AppTranslation : BaseEntity<Guid>, IAuditable
{
    /// <summary>Language of this translation.</summary>
    public LanguageCode LanguageCode { get; private set; } = null!;
    /// <summary>Localized name.</summary>
    public string DisplayName { get; private set; } = string.Empty;
    /// <summary>Localized description.</summary>
    public string? Description { get; private set; }

    private AppTranslation()
    {
    }

    /// <summary>
    /// Creates a translation that shares the app id.
    /// </summary>
    /// <param name="appId">App id</param>
    /// <param name="languageCode">Language</param>
    /// <param name="displayName">Localized name</param>
    /// <param name="description">Localized description</param>
    /// <returns>The translation</returns>
    internal static AppTranslation Create(
        Guid appId,
        LanguageCode languageCode,
        string displayName,
        string? description)
    {
        var translation = new AppTranslation
        {
            Id = appId,
            LanguageCode = languageCode,
        };
        translation.UpdateContent(displayName, description);

        return translation;
    }

    /// <summary>
    /// Replaces the localized text.
    /// </summary>
    /// <param name="displayName">Localized name</param>
    /// <param name="description">Localized description</param>
    internal void UpdateContent(
        string displayName,
        string? description)
    {
        Guard.NotEmpty(displayName, "Display name");

        DisplayName = displayName;
        Description = description;
    }
}
