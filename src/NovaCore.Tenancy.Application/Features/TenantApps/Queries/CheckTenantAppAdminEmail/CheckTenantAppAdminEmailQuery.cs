namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.CheckTenantAppAdminEmail;

public sealed record CheckTenantAppAdminEmailQuery(
    Guid TenantAppId,
    string Email) : IQuery<string>;
