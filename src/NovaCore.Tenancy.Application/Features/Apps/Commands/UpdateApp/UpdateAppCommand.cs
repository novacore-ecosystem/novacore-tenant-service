using NovaCore.Tenancy.Application.Features.Bootstrap.Common;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.UpdateApp;

public sealed record UpdateAppCommand(
    Guid Id,
    string Name,
    string? Description,
    bool IsActive) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(ClientSettingsScopeKind.App, Id);
}
