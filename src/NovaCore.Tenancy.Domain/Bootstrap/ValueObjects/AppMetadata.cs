using NovaCore.BuildingBlock.Domain.Metadata;

namespace NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

/// <summary>
/// Settings of an app at one level; a key that was never set means the level above decides
/// </summary>
public sealed class AppMetadata : MetadataBase
{
    /// <summary>How accounts are created</summary>
    [Metadata("registration")]
    public RegistrationSettings? Registration { get => Get<RegistrationSettings>(); set => Set(value); }

    /// <summary>
    /// Copies the settings with the given sections replaced; a section left null is kept
    /// </summary>
    /// <param name="registration">New registration section</param>
    /// <param name="branding">New branding section</param>
    /// <returns>The new settings</returns>
    public AppMetadata With(
        RegistrationSettings? registration,
        BrandingSettings? branding)
    {
        var copy = FromJson<AppMetadata>(ToJson());
        if (registration is not null) copy.Registration = registration;
        if (branding is not null) copy.Branding = branding;

        return copy;
    }

    /// <summary>Identity of the business shown by the app</summary>
    [Metadata("branding")]
    public BrandingSettings? Branding { get => Get<BrandingSettings>(); set => Set(value); }
}
