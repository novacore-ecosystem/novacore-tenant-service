using NovaCore.Tenancy.Application.Features.Tenants.DTOs;

namespace NovaCore.Tenancy.Application.Features.Tenants.Queries.ListTenants;

public sealed record ListTenantsQuery(
    string? Search,
    int PageNumber,
    int PageSize) : IQuery<PaginatedResult<TenantListItemDto>>;
