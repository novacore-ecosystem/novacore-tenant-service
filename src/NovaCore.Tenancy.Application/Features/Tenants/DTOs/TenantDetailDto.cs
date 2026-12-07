using NovaCore.Tenancy.Domain.Enums;

namespace NovaCore.Tenancy.Application.Features.Tenants.DTOs;

public sealed record TenantDetailDto(
    Guid Id,
    string Code,
    string Name,
    string? LogoUrl,
    string? FaviconUrl,
    TenantStatus Status,
    int Version,
    DateTime CreatedAt,
    DateTime UpdatedAt);
