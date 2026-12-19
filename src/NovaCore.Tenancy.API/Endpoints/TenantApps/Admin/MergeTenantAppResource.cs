using System.Text.Json.Nodes;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.MergeTenantAppResource;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed record MergeTenantAppResourceRequest(
    JsonObject? Configuration,
    JsonObject? Dictionary);

public sealed class MergeTenantAppResourceEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Merge Tenant App Resource API",
        "",
        "## User story",
        "As a tenant admin, I change some keys of the configuration or dictionary a front end reads.",
        "",
        "## Notes",
        "- Requires permission `tenant:manage`.",
        "- Route values: `id`. `language` (max 10) selects the language; without it the content is the fallback.",
        "- Objects merge key by key, other values and arrays are replaced, and a null removes its key.",
        "- A part that is not sent stays as it is.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPatch("/admin/tenant-apps/{id:guid}/resources", async (
            [FromRoute] Guid id,
            [FromQuery] string? language,
            [FromBody] MergeTenantAppResourceRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new MergeTenantAppResourceCommand(
                id,
                language,
                request.Configuration,
                request.Dictionary);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_MergeTenantAppResource")
        .WithDisplayName("Merge Tenant App Resource API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
