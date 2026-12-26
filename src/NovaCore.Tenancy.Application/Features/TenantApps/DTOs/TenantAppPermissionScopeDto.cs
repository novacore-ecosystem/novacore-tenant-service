namespace NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

public sealed record TenantAppPermissionScopeDto(
    string[] PermissionKeys,
    bool BoundaryEnabled,
    int Version);
