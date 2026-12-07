using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.DTOs;

namespace NovaCore.Tenancy.Application.Features.Tenants.Queries.ListTenants;

public sealed class ListTenantsHandler(ITenantReadService tenantReadService)
    : IQueryHandler<ListTenantsQuery, PaginatedResult<TenantListItemDto>>
{
    public Task<PaginatedResult<TenantListItemDto>> Handle(
        ListTenantsQuery request,
        CancellationToken ct = default)
        => tenantReadService.SearchAsync(
            request.Search,
            request.PageNumber,
            request.PageSize,
            ct);
}
