using NovaCore.Tenancy.Application.Features.Common;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.GetTenantAppResource;

public sealed record GetTenantAppResourceQuery(
    Guid Id,
    string? Language) : IQuery<ResourceDto>;
