using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Domain.Entities.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.GetTenantApp;

public sealed class GetTenantAppHandler(
    ITenantAppReadService tenantAppReadService)
    : IQueryHandler<GetTenantAppQuery, TenantAppDetailDto>
{
    public async Task<TenantAppDetailDto> Handle(
        GetTenantAppQuery request,
        CancellationToken ct = default)
    {
        return await tenantAppReadService.GetDetailAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(TenantApp), request.Id);
    }
}
