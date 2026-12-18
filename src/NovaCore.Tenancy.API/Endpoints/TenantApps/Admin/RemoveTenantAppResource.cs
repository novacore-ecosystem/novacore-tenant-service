using NovaCore.Tenancy.Application.Features.TenantApps.Commands.RemoveTenantAppResource;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class RemoveTenantAppResourceEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Remove Tenant App Resource API",
        "",
        "## User story",
        "As a user with the right permission, I can remove tenant app resource.",
        "",
        "## Notes",
        "- Requires permission `tenant:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/tenant-apps/{id:guid}/resources", async (
            [FromRoute] Guid id,
            [FromQuery] string? language,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveTenantAppResourceCommand(
                id,
                language);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_RemoveTenantAppResource")
        .WithDisplayName("Remove Tenant App Resource API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
