using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.PatchTenantAppLanguage;

public sealed record PatchTenantAppLanguageCommand(
    Guid Id,
    LanguageSettings Patch) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(ClientSettingsScopeKind.TenantApp, Id);
}
