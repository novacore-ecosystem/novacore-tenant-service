using NovaCore.Tenancy.Domain.Tenants;
using NovaCore.Tenancy.Application.Abstractions.Persistence.PublicLookup;
using NovaCore.Tenancy.Application.Features.PublicLookup.DTOs;

namespace NovaCore.Tenancy.Application.Features.PublicLookup.Queries.GetPublicClientKey;

public sealed class GetPublicClientKeyHandler(
    IPublicLookupReadService readService,
    TimeProvider timeProvider)
    : IQueryHandler<GetPublicClientKeyQuery, PublicClientKeyDto>
{
    public async Task<PublicClientKeyDto> Handle(
        GetPublicClientKeyQuery request,
        CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var key = await readService.FindClientKeyAsync(
            request.TenantCode.Trim(),
            request.AppCode.Trim(),
            now,
            ct)
            ?? throw new NotFoundException(nameof(Tenant), request.TenantCode);

        return new PublicClientKeyDto(key);
    }
}
