using NovaCore.Tenancy.Application.Features.Bootstrap.Common;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.ResetTenantAppLanguage;

public sealed record ResetTenantAppLanguageCommand(Guid Id) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(ClientSettingsScopeKind.TenantApp, Id);
}
