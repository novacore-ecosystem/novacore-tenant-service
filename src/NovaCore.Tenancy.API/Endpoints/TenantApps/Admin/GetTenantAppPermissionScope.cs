using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Application.Features.TenantApps.Queries.GetTenantAppPermissionScope;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class GetTenantAppPermissionScopeEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Tenant App Permission Scope API",
        "",
        "## User story",
        "As a platform admin, I read the permissions a tenant may delegate on one app.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:view`.",
        "- Route values: `id` is the tenant app id.",
        "- `boundaryEnabled` tells whether grants inside the tenant on this app are limited to this scope.",
        "- `version` rises on every change of the scope.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tenant-apps/{id:guid}/permissions", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var response = await sender.Send(
                new GetTenantAppPermissionScopeQuery(id),
                ct);
            return ApiResponse<TenantAppPermissionScopeDto>.Ok(response);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.View)
        .WithSummary("Tenancy_GetTenantAppPermissionScope")
        .WithDisplayName("Get Tenant App Permission Scope API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<TenantAppPermissionScopeDto>>();
    }
}
