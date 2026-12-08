using NovaCore.BuildingBlock.Contract.Tenants.Cache;

namespace NovaCore.Tenancy.Application.Features.Configurations.Queries.GetTenantConfiguration;

public sealed record GetTenantConfigurationQuery(
    string ServiceCode,
    Guid? TenantId,
    string? TenantCode) : IQuery<TenantConfigurationDocument>;
