using NovaCore.Tenancy.Domain.Enums;

namespace NovaCore.Tenancy.Application.Features.Configurations.DTOs;

public sealed record TenantConfigurationSourceDto(
    Guid TenantId,
    string TenantCode,
    string Name,
    TenantStatus Status,
    int Version,
    IReadOnlyList<StoredConnectionDto> Overrides,
    IReadOnlyList<StoredConnectionDto> Templates,
    IReadOnlyList<StoredSettingDto> Settings);
