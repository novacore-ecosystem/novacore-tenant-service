using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.SetAppSettings;

public sealed record SetAppSettingsCommand(
    Guid Id,
    RegistrationSettings? Registration,
    BrandingSettings? Branding) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(ClientSettingsScopeKind.App, Id);
}
