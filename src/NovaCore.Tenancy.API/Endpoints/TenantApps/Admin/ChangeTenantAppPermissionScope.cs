using NovaCore.Tenancy.Application.Features.TenantApps.Commands.ChangeTenantAppPermissionScope;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public record ChangeTenantAppPermissionScopeRequest(
    string[]? Grant,
    string[]? Revoke);

public sealed class ChangeTenantAppPermissionScopeEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Change Tenant App Permission Scope API",
        "",
        "## User story",
        "As a platform admin, I add and remove the permissions a tenant may delegate on one app.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:assign-permission`.",
        "- Route values: `id` is the tenant app id.",
        "- Applies a delta: keys in `grant` are added, keys in `revoke` are removed; the rest stay.",
        "- A key in both lists is rejected. Keys look like `service:resource:action`.",
        "- Raises the tenant version and drops the cached configuration.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tenant-apps/{id:guid}/permissions", async (
            [FromRoute] Guid id,
            [FromBody] ChangeTenantAppPermissionScopeRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ChangeTenantAppPermissionScopeCommand(
                id,
                request.Grant ?? [],
                request.Revoke ?? []);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.AssignPermission)
        .WithSummary("Tenancy_ChangeTenantAppPermissionScope")
        .WithDisplayName("Change Tenant App Permission Scope API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
