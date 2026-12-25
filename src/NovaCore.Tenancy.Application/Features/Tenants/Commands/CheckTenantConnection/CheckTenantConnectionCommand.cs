using NovaCore.Tenancy.Application.Features.Tenants.Common;
using NovaCore.Tenancy.Domain.Common;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.CheckTenantConnection;

public sealed record CheckTenantConnectionCommand(
    Guid TenantId,
    string ServiceCode,
    string Name,
    ConnectionPartsInput? Parts = null) : ICommand<ConnectionCheckResultDto>;

public sealed record ConnectionCheckResultDto(
    ConnectionCheckStatus Status,
    DateTime CheckedAt,
    string? Error);
