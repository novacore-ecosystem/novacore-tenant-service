using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.GetTenantApp;

public sealed record GetTenantAppQuery(Guid Id) : IQuery<TenantAppDetailDto>;
