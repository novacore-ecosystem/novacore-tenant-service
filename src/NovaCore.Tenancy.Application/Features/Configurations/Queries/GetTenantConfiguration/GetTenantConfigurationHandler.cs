using NovaCore.Tenancy.Application.Abstractions.Caching;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Configurations;
using NovaCore.Tenancy.Application.Features.Configurations.Common;
using NovaCore.BuildingBlock.Contract.Tenants.Cache;
using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Configurations.Queries.GetTenantConfiguration;

public sealed class GetTenantConfigurationHandler(
    ITenantConfigurationReadService configurationReadService,
    ITenantConfigurationCache configurationCache,
    TenantConfigurationBuilder configurationBuilder)
    : IQueryHandler<GetTenantConfigurationQuery, TenantConfigurationDocument>
{
    public async Task<TenantConfigurationDocument> Handle(
        GetTenantConfigurationQuery request,
        CancellationToken ct = default)
    {
        var serviceCode = ServiceCode.Create(request.ServiceCode);
        var tenantCode = TenantCode.Create(
            await ResolveTenantCodeAsync(request, ct));

        var cached = await configurationCache.GetAsync(
            serviceCode.Value,
            tenantCode.Value,
            ct);
        if (cached is not null) return cached;

        var source = await configurationReadService.FindAsync(
            serviceCode,
            tenantCode,
            ct)
            ?? throw new NotFoundException("Tenant or service", $"{tenantCode.Value}/{serviceCode.Value}");
        var document = configurationBuilder.Build(serviceCode.Value, source);
        await configurationCache.SetAsync(
            serviceCode.Value,
            document,
            ct);

        return document;
    }

    /// <summary>
    /// Gets the tenant code of the request
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>The tenant code</returns>
    private async Task<string> ResolveTenantCodeAsync(
        GetTenantConfigurationQuery request,
        CancellationToken ct = default)
    {
        if (request.TenantId is not { } tenantId) return request.TenantCode!;

        return await configurationReadService.FindTenantCodeAsync(tenantId, ct)
            ?? throw new NotFoundException("Tenant", tenantId);
    }
}
