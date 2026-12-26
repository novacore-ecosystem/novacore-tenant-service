namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppPermissionBoundary;

public sealed record SetTenantAppPermissionBoundaryCommand(
    Guid Id,
    bool Enabled) : ICommand;
