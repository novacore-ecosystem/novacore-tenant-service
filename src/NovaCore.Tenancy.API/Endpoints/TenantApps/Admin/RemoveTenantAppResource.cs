using NovaCore.Tenancy.Application.Features.Common;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.RemoveTenantAppResource;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class RemoveTenantAppResourceEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Remove Tenant App Resource API",
        "",
        "## User story",
        "As a tenant admin, I remove the tenant specific configuration or dictionary of an app.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:manage`.",
        "- Route values: `id`.",
        "- `language` is a supported language code, or `base` for the shared content; any other value is rejected.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/tenant-apps/{id:guid}/resources/{language}", async (
            [FromRoute] Guid id,
            [FromRoute] string language,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveTenantAppResourceCommand(
                id,
                ResourceLanguage.FromRoute(language));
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
