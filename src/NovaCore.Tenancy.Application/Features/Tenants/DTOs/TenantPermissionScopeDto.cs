namespace NovaCore.Tenancy.Application.Features.Tenants.DTOs;

public sealed record TenantPermissionScopeDto(
    string[] PermissionKeys,
    bool BoundaryEnabled);
