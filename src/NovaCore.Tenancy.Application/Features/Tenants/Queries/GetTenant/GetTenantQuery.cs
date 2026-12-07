using NovaCore.Tenancy.Application.Features.Tenants.DTOs;

namespace NovaCore.Tenancy.Application.Features.Tenants.Queries.GetTenant;

public sealed record GetTenantQuery(Guid Id) : IQuery<TenantDetailDto>;
