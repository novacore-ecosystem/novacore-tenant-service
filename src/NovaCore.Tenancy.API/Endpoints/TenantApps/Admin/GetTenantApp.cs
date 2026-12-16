using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Application.Features.TenantApps.Queries.GetTenantApp;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class GetTenantAppEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/tenant-apps/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetTenantAppQuery(id);
                    var response = await sender.Send(query, ct);
                    return ApiResponse<TenantAppDetailDto>.Ok(response);
                })
            .WithTags("TenantApps (Admin)")
            .RequirePermissions(TenancyPermissions.Tenant.View)
            .WithSummary("Tenancy_GetTenantApp")
            .WithDisplayName("Get Tenant App API")
            .Produces<ApiResponse<TenantAppDetailDto>>();
    }
}
