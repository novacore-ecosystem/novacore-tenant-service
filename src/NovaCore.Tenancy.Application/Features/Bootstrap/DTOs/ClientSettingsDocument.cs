using NovaCore.Tenancy.Domain.Settings;

namespace NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;

public sealed record ClientSettingsDocument(
    string Version,
    RegistrationSettings? Registration,
    BrandingSettings? Branding);
