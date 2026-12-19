using NovaCore.Tenancy.Application.Features.Bootstrap.Common;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.RevokeTenantAppClient;

public sealed record RevokeTenantAppClientCommand(
    Guid Id) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(
        ClientSettingsScopeKind.TenantAppClient,
        Id);
}
