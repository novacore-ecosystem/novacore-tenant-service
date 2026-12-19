using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.ListTenantApps;

public sealed record ListTenantAppsQuery(
    Guid TenantId) : IQuery<TenantAppListItemDto[]>;
