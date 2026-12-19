namespace NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

/// <summary>
/// Identity of a business shown by an app
/// </summary>
public sealed class BrandingSettings
{
    /// <summary>Name of the business</summary>
    public string? BusinessName { get; set; }
    /// <summary>Address of the logo</summary>
    public string? LogoUrl { get; set; }
}
