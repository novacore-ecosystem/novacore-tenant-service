using NovaCore.Tenancy.Domain.Enums;

namespace NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

public sealed record TenantAppListItemDto(
    Guid Id,
    Guid AppId,
    string AppCode,
    string AppName,
    TenantAppStatus Status,
    DateTime? ExpiresAt,
    int Revision);
