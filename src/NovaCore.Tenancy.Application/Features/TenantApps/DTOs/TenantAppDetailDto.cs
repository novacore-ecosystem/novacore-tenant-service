using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;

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
    string?[] Languages,
    string? Note);
