using System.Text.Json.Nodes;
using NovaCore.Tenancy.Application.Features.Bootstrap.Common;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.MergeTenantAppResource;

public sealed record MergeTenantAppResourceCommand(
    Guid Id,
    string? Language,
    JsonObject? Configuration,
    JsonObject? Dictionary) : ICommand, IAffectsClientSettings
{
    public ClientSettingsScope Scope => new(ClientSettingsScopeKind.TenantApp, Id);
}
