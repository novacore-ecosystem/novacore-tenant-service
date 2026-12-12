using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Application.Features.TenantApps.Queries.ListTenantApps;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps;

public sealed class ListTenantAppsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/tenants/{tenantId:guid}/apps", async (
            [FromRoute] Guid tenantId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListTenantAppsQuery(tenantId);
            var response = await sender.Send(query, ct);
            return ApiResponse<TenantAppListItemDto[]>.Ok(response);
        })
        .WithTags("TenantApps")
        .RequirePermissions(TenancyPermissions.Tenant.View)
        .WithSummary("Tenancy_ListTenantApps")
        .WithDisplayName("List Tenant Apps API")
        .Produces<ApiResponse<TenantAppListItemDto[]>>();
    }
}
