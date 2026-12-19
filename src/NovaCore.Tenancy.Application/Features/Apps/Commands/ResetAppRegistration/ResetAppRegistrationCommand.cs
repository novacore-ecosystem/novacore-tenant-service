using NovaCore.Tenancy.Application.Features.Bootstrap.Common;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.ResetAppRegistration;

public sealed record ResetAppRegistrationCommand(Guid Id) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(ClientSettingsScopeKind.App, Id);
}
