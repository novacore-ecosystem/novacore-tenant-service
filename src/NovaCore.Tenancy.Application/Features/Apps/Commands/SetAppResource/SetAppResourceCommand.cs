using NovaCore.Tenancy.Application.Features.Bootstrap.Common;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.SetAppResource;

public sealed record SetAppResourceCommand(
    Guid Id,
    string? Language,
    string? ConfigurationJson,
    string? DictionaryJson) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(ClientSettingsScopeKind.App, Id);
}
