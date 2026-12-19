using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;

namespace NovaCore.Tenancy.Application.Features.Tenants.DTOs;

public sealed record TenantDetailDto(
    Guid Id,
    string Code,
    string Name,
    string? LogoUrl,
    string? FaviconUrl,
    TenantStatus Status,
    int Version,
    string SettingsJson,
    DateTime CreatedAt,
    DateTime UpdatedAt);
