using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.PatchAppRegistration;

public sealed record PatchAppRegistrationCommand(
    Guid Id,
    RegistrationSettings Patch) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(ClientSettingsScopeKind.App, Id);
}
