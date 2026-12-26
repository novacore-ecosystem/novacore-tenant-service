using NovaCore.Tenancy.Application.Features.PublicLookup.DTOs;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.PublicLookup;

public interface IPublicLookupReadService
{
    Task<PublicTenantDto[]> SearchTenantsAsync(
        string search,
        int take,
        CancellationToken ct = default);

    Task<string?> FindClientKeyAsync(
        string tenantCode,
        string appCode,
        DateTime now,
        CancellationToken ct = default);
}
