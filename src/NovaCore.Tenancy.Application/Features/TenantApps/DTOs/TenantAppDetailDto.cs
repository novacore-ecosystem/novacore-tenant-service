using NovaCore.Tenancy.Domain.Enums;

namespace NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

public sealed record TenantAppDetailDto(
    Guid Id,
    Guid TenantId,
    Guid AppId,
    string AppCode,
    TenantAppStatus Status,
    DateTime? ExpiresAt,
    int Revision,
    string SettingsJson,
    string?[] Languages);
