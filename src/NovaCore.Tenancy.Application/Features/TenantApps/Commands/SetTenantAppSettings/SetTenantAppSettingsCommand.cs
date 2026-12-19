using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppSettings;

public sealed record SetTenantAppSettingsCommand(
    Guid Id,
    RegistrationSettings? Registration,
    BrandingSettings? Branding) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(
        ClientSettingsScopeKind.TenantApp,
        Id);
}
