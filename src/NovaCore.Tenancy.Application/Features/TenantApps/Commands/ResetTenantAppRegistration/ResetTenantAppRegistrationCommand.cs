using NovaCore.Tenancy.Application.Features.Bootstrap.Common;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.ResetTenantAppRegistration;

public sealed record ResetTenantAppRegistrationCommand(Guid Id) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(ClientSettingsScopeKind.TenantApp, Id);
}
