using NovaCore.Tenancy.Domain.Enums;

namespace NovaCore.Tenancy.Application.Features.Tenants.DTOs;

public sealed record TenantListItemDto(
    Guid Id,
    string Code,
    string Name,
    TenantStatus Status,
    DateTime CreatedAt);
