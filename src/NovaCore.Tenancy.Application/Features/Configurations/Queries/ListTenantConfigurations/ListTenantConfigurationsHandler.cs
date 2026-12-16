using NovaCore.Tenancy.Application.Abstractions.Persistence.Configurations;
using NovaCore.Tenancy.Application.Features.Configurations.Common;
using NovaCore.BuildingBlock.Contract.Tenants.Cache;
using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Configurations.Queries.ListTenantConfigurations;

public sealed class ListTenantConfigurationsHandler(
    ITenantConfigurationReadService configurationReadService,
    TenantConfigurationBuilder configurationBuilder)
    : IQueryHandler<ListTenantConfigurationsQuery, IReadOnlyList<TenantConfigurationDocument>>
{
    public async Task<IReadOnlyList<TenantConfigurationDocument>> Handle(
        ListTenantConfigurationsQuery request,
        CancellationToken ct = default)
    {
        var serviceCode = ServiceCode.Create(request.ServiceCode);
        var sources = await configurationReadService.ListAsync(serviceCode, ct);

        return [.. sources.Select(source => configurationBuilder.Build(
            serviceCode.Value,
            source))];
    }
}
