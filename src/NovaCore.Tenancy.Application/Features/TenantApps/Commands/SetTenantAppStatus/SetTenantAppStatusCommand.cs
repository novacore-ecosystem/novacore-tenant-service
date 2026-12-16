using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Domain.Enums;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppStatus;

public sealed record SetTenantAppStatusCommand(
    Guid Id,
    TenantAppStatus Status,
    DateTime? ExpiresAt) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(
        ClientSettingsScopeKind.TenantApp,
        Id);
}
