using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;

namespace NovaCore.Tenancy.Application.Features.Tenants.DTOs;

public sealed record TenantListItemDto(
    Guid Id,
    string Code,
    string Name,
    TenantStatus Status,
    DateTime CreatedAt);
