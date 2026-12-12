using NovaCore.BuildingBlock.Domain.Metadata;

namespace NovaCore.Tenancy.Domain.Settings;

/// <summary>
/// Settings of an app at one level; a key that was never set means the level above decides.
/// </summary>
public sealed class AppMetadata : MetadataBase
{
    /// <summary>How accounts are created.</summary>
    [Metadata("registration")]
    public RegistrationSettings? Registration { get => Get<RegistrationSettings>(); set => Set(value); }

    /// <summary>Identity of the business shown by the app.</summary>
    [Metadata("branding")]
    public BrandingSettings? Branding { get => Get<BrandingSettings>(); set => Set(value); }
}
