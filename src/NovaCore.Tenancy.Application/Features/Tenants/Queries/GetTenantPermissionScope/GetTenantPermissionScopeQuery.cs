using NovaCore.Tenancy.Application.Features.Tenants.DTOs;

namespace NovaCore.Tenancy.Application.Features.Tenants.Queries.GetTenantPermissionScope;

public sealed record GetTenantPermissionScopeQuery(Guid Id) : IQuery<TenantPermissionScopeDto>;
