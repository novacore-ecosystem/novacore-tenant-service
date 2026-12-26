using NovaCore.Tenancy.Application.Features.Tenants.DTOs;
using NovaCore.Tenancy.Application.Features.Tenants.Queries.GetTenantPermissionScope;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public sealed class GetTenantPermissionScopeEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Tenant Permission Scope API",
        "",
        "## User story",
        "As a platform admin, I read the permissions a tenant may delegate to its users.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:view`.",
        "- Route values: `id`.",
        "- `boundaryEnabled` tells whether grants inside the tenant are limited to this scope.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tenants/{id:guid}/permissions", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var response = await sender.Send(
                new GetTenantPermissionScopeQuery(id),
                ct);
            return ApiResponse<TenantPermissionScopeDto>.Ok(response);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.View)
        .WithSummary("Tenancy_GetTenantPermissionScope")
        .WithDisplayName("Get Tenant Permission Scope API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<TenantPermissionScopeDto>>();
    }
}
