using NovaCore.Tenancy.Application.Features.PublicLookup.DTOs;

namespace NovaCore.Tenancy.Application.Features.PublicLookup.Queries.SearchPublicTenants;

public sealed record SearchPublicTenantsQuery(
    string Search,
    int Take) : IQuery<PublicTenantDto[]>;
