using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.PatchAppLanguage;

public sealed record PatchAppLanguageCommand(
    Guid Id,
    LanguageSettings Patch) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(ClientSettingsScopeKind.App, Id);
}
