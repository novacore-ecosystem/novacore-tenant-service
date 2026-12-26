using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.ListTenantAppClients;

public sealed record ListTenantAppClientsQuery(
    Guid TenantAppId) : IQuery<TenantAppClientListItemDto[]>;
