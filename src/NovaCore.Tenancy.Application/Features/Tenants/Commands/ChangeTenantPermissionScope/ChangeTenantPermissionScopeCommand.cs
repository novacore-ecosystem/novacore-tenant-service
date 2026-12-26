namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.ChangeTenantPermissionScope;

public sealed record ChangeTenantPermissionScopeCommand(
    Guid Id,
    string[] Grant,
    string[] Revoke) : ICommand;
