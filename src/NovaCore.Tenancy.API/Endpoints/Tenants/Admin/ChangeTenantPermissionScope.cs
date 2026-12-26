using NovaCore.Tenancy.Application.Features.Tenants.Commands.ChangeTenantPermissionScope;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public record ChangeTenantPermissionScopeRequest(
    string[]? Grant,
    string[]? Revoke);

public sealed class ChangeTenantPermissionScopeEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Change Tenant Permission Scope API",
        "",
        "## User story",
        "As a platform admin, I add and remove the permissions a tenant may delegate.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:manage`.",
        "- Route values: `id`.",
        "- Applies a delta: keys in `grant` are added, keys in `revoke` are removed; the rest stay.",
        "- A key in both lists is rejected. Keys look like `service:resource:action`.",
        "- Raises the tenant version only when the scope changed.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tenants/{id:guid}/permissions", async (
            [FromRoute] Guid id,
            [FromBody] ChangeTenantPermissionScopeRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ChangeTenantPermissionScopeCommand(
                id,
                request.Grant ?? [],
                request.Revoke ?? []);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_ChangeTenantPermissionScope")
        .WithDisplayName("Change Tenant Permission Scope API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
