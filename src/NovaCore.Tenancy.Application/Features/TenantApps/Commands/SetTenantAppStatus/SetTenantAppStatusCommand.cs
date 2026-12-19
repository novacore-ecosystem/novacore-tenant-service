using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;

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
