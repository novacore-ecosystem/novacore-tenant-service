using NovaCore.Tenancy.Application.Abstractions.Persistence.PublicLookup;
using NovaCore.Tenancy.Application.Features.PublicLookup.DTOs;

namespace NovaCore.Tenancy.Application.Features.PublicLookup.Queries.SearchPublicTenants;

public sealed class SearchPublicTenantsHandler(
    IPublicLookupReadService readService)
    : IQueryHandler<SearchPublicTenantsQuery, PublicTenantDto[]>
{
    public Task<PublicTenantDto[]> Handle(
        SearchPublicTenantsQuery request,
        CancellationToken ct = default)
        => readService.SearchTenantsAsync(
            request.Search.Trim(),
            request.Take,
            ct);
}
