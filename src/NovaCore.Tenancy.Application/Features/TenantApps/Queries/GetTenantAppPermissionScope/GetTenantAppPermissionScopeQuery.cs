using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.GetTenantAppPermissionScope;

public sealed record GetTenantAppPermissionScopeQuery(Guid Id) : IQuery<TenantAppPermissionScopeDto>;
