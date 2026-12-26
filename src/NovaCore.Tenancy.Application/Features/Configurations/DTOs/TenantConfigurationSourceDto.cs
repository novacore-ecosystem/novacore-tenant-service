using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;

namespace NovaCore.Tenancy.Application.Features.Configurations.DTOs;

public sealed record TenantConfigurationSourceDto(
    Guid TenantId,
    string TenantCode,
    string Name,
    TenantStatus Status,
    int Version,
    IReadOnlyList<StoredConnectionDto> Overrides,
    IReadOnlyList<StoredConnectionDto> Templates,
    IReadOnlyList<StoredSettingDto> Settings,
    bool PermissionBoundaryEnabled,
    string[] PermissionKeys);
