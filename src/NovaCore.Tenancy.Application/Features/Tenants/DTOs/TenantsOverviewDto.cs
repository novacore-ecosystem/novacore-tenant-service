using NovaCore.Tenancy.Domain.Tenants.Enums;

namespace NovaCore.Tenancy.Application.Features.Tenants.DTOs;

public sealed record TenantsOverviewDto(
    int TotalTenants,
    int ActiveTenants,
    int SuspendedTenants,
    int DisabledTenants,
    int ActiveTenantApps,
    TenantAppCountDto[] Tenants,
    AppUsageDto[] Apps);

public sealed record TenantAppCountDto(
    Guid TenantId,
    string Code,
    string Name,
    TenantStatus Status,
    int ActiveApps);

public sealed record AppUsageDto(
    Guid AppId,
    string Code,
    string Name,
    int ActiveTenants);
