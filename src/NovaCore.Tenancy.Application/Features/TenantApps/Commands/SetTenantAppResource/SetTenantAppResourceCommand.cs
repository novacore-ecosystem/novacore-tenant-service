using NovaCore.Tenancy.Application.Features.Bootstrap.Common;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppResource;

public sealed record SetTenantAppResourceCommand(
    Guid Id,
    string? Language,
    string? ConfigurationJson,
    string? DictionaryJson) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(
        ClientSettingsScopeKind.TenantApp,
        Id);
}
