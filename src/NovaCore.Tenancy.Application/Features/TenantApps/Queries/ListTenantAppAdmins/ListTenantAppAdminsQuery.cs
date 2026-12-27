using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.ListTenantAppAdmins;

public sealed record ListTenantAppAdminsQuery(Guid TenantAppId) : IQuery<TenantAppAdminDto[]>;
