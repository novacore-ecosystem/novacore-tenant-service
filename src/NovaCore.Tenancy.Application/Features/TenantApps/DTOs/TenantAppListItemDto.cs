using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;

namespace NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

public sealed record TenantAppListItemDto(
    Guid Id,
    Guid AppId,
    string AppCode,
    string AppName,
    TenantAppStatus Status,
    DateTime? ExpiresAt,
    int Revision,
    string? Note);
