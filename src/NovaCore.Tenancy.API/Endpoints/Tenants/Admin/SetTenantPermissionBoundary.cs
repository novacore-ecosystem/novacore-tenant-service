using NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantPermissionBoundary;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public record SetTenantPermissionBoundaryRequest(bool Enabled);

public sealed class SetTenantPermissionBoundaryEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Tenant Permission Boundary API",
        "",
        "## User story",
        "As a platform admin, I turn enforcement of a tenant permission scope on or off.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:manage`.",
        "- Route values: `id`.",
        "- While off, the scope is stored but the tenant may delegate any permission.",
        "- Raises the tenant version only when the switch changed.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tenants/{id:guid}/permission-boundary", async (
            [FromRoute] Guid id,
            [FromBody] SetTenantPermissionBoundaryRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetTenantPermissionBoundaryCommand(id, request.Enabled);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_SetTenantPermissionBoundary")
        .WithDisplayName("Set Tenant Permission Boundary API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
