namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantPermissionBoundary;

public sealed record SetTenantPermissionBoundaryCommand(
    Guid Id,
    bool Enabled) : ICommand;
