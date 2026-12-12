using NovaCore.Tenancy.Application.Features.Apps.DTOs;
using NovaCore.Tenancy.Application.Features.Bootstrap.Common;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.CreateAppClient;

public sealed record CreateAppClientCommand(
    Guid AppId,
    string Name,
    DateTime? ExpiresAt) : ICommand<AppClientCreatedDto>, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(ClientSettingsScopeKind.App, AppId);
}
