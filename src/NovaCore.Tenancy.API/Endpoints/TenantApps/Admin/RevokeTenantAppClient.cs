using NovaCore.Tenancy.Application.Features.TenantApps.Commands.RevokeTenantAppClient;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class RevokeTenantAppClientEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Revoke Tenant App Client API",
        "",
        "## User story",
        "As a user with the right permission, I can revoke tenant app client.",
        "",
        "## Notes",
        "- Requires permission `tenant:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tenant-app-clients/{id:guid}/revoke", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RevokeTenantAppClientCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_RevokeTenantAppClient")
        .WithDisplayName("Revoke Tenant App Client API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
