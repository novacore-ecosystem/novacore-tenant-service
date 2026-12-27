using NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppPermissionBoundary;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public record SetTenantAppPermissionBoundaryRequest(bool Enabled);

public sealed class SetTenantAppPermissionBoundaryEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Tenant App Permission Boundary API",
        "",
        "## User story",
        "As a platform admin, I turn enforcement of a tenant permission scope on one app on or off.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:assign-permission`.",
        "- Route values: `id` is the tenant app id.",
        "- While off, the scope is stored but the tenant may delegate any permission on this app.",
        "- Raises the tenant version and drops the cached configuration.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tenant-apps/{id:guid}/permission-boundary", async (
            [FromRoute] Guid id,
            [FromBody] SetTenantAppPermissionBoundaryRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetTenantAppPermissionBoundaryCommand(id, request.Enabled);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.AssignPermission)
        .WithSummary("Tenancy_SetTenantAppPermissionBoundary")
        .WithDisplayName("Set Tenant App Permission Boundary API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
