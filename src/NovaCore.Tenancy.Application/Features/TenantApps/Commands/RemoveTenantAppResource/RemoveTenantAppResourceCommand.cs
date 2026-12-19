using NovaCore.Tenancy.Application.Features.Bootstrap.Common;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.RemoveTenantAppResource;

public sealed record RemoveTenantAppResourceCommand(
    Guid Id,
    string? Language) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(
        ClientSettingsScopeKind.TenantApp,
        Id);
}
