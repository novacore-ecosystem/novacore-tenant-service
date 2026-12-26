namespace NovaCore.Tenancy.Application.Features.Configurations.DTOs;

public sealed record AppPermissionScopeDto(
    Guid AppId,
    bool BoundaryEnabled,
    string[] PermissionKeys,
    int Version);
