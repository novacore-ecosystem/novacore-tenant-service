using NovaCore.Tenancy.Contracts.Configuration;

namespace NovaCore.Tenancy.Application.Features.Configurations.Queries.GetTenantConfiguration;

public sealed record GetTenantConfigurationQuery(
    string ServiceCode,
    Guid? TenantId,
    string? TenantCode) : IQuery<TenantConfigurationDocument>;
