using NovaCore.Tenancy.Application.Features.Common;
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
        "- Requires permission `tenant-service:tenants:update`.",
        "- Route values: `id`. `language` is a supported language code, or `base` for the content shared by every language. Any other value is rejected.",
        "- Objects merge key by key, other values and arrays are replaced, and a null removes its key.",
        "- A part that is not sent stays as it is.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPatch("/admin/tenant-apps/{id:guid}/resources/{language}", async (
            [FromRoute] Guid id,
            [FromRoute] string language,
            [FromBody] MergeTenantAppResourceRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new MergeTenantAppResourceCommand(
                id,
                ResourceLanguage.FromRoute(language),
                request.Configuration,
                request.Dictionary);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Update)
        .WithSummary("Tenancy_MergeTenantAppResource")
        .WithDisplayName("Merge Tenant App Resource API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
