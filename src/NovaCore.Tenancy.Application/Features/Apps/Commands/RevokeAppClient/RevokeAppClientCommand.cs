using NovaCore.Tenancy.Application.Features.Bootstrap.Common;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.RevokeAppClient;

public sealed record RevokeAppClientCommand(
    Guid Id) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(
        ClientSettingsScopeKind.AppClient,
        Id);
}
