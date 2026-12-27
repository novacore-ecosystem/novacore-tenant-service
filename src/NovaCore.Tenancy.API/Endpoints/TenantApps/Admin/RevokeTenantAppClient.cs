using NovaCore.Tenancy.Application.Features.TenantApps.Commands.RevokeTenantAppClient;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class RevokeTenantAppClientEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Revoke Tenant App Client API",
        "",
        "## User story",
        "As a tenant admin, I revoke a client key of a tenant app.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:revoke-client`.",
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
        .RequirePermissions(TenancyPermissions.Tenant.RevokeClient)
        .WithSummary("Tenancy_RevokeTenantAppClient")
        .WithDisplayName("Revoke Tenant App Client API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
