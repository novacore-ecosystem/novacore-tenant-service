using NovaCore.Tenancy.Domain.Settings;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppSettings;

public sealed record SetTenantAppSettingsCommand(
    Guid Id,
    RegistrationSettings? Registration,
    BrandingSettings? Branding) : ICommand;
