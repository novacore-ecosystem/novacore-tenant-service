using NovaCore.Tenancy.Application.Features.Tenants.Common;
using NovaCore.Tenancy.Domain.Common;

namespace NovaCore.Tenancy.Application.Features.Tenants.Queries.ListTenantConnections;

public sealed record ListTenantConnectionsQuery(Guid TenantId) : IQuery<TenantConnectionDto[]>;

public sealed record TenantConnectionDto(
    string ServiceCode,
    string Name,
    DataProvider Provider,
    string MaskedValue,
    ConnectionPartsDto? Parts,
    string? Note,
    ConnectionCheckStatus? LastCheckStatus,
    DateTime? LastCheckedAt,
    string? LastCheckError);
