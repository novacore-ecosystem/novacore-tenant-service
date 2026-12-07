using NovaCore.Tenancy.Contracts.Configuration;

namespace NovaCore.Tenancy.Application.Features.Configurations.Queries.ListTenantConfigurations;

public sealed record ListTenantConfigurationsQuery(string ServiceCode)
    : IQuery<IReadOnlyList<TenantConfigurationDocument>>;
