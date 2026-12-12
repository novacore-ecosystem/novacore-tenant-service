using NovaCore.Tenancy.Application.Features.Bootstrap.Common;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.RemoveAppResource;

public sealed record RemoveAppResourceCommand(
    Guid Id,
    string? Language) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(ClientSettingsScopeKind.App, Id);
}
