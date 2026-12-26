namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.ChangeTenantAppPermissionScope;

public sealed record ChangeTenantAppPermissionScopeCommand(
    Guid Id,
    string[] Grant,
    string[] Revoke) : ICommand;
