using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.PatchTenantAppRegistration;

public sealed record PatchTenantAppRegistrationCommand(
    Guid Id,
    RegistrationSettings Patch) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(ClientSettingsScopeKind.TenantApp, Id);
}
