using NovaCore.BuildingBlock.Contract.Tenants.Cache;

namespace NovaCore.Tenancy.Application.Features.Configurations.Queries.ListTenantConfigurations;

public sealed record ListTenantConfigurationsQuery(string ServiceCode)
    : IQuery<IReadOnlyList<TenantConfigurationDocument>>;
