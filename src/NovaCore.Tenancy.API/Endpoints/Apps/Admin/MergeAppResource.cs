using NovaCore.Tenancy.Application.Features.Common;
using System.Text.Json.Nodes;
using NovaCore.Tenancy.Application.Features.Apps.Commands.MergeAppResource;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed record MergeAppResourceRequest(
    JsonObject? Configuration,
    JsonObject? Dictionary);

public sealed class MergeAppResourceEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Merge App Resource API",
        "",
        "## User story",
        "As a platform admin, I change some keys of the configuration or dictionary a front end reads.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:apps:manage`.",
        "- Route values: `id`. `language` is a supported language code, or `base` for the content shared by every language. Any other value is rejected.",
        "- Objects merge key by key, other values and arrays are replaced, and a null removes its key.",
        "- A part that is not sent stays as it is.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPatch("/admin/apps/{id:guid}/resources/{language}", async (
            [FromRoute] Guid id,
            [FromRoute] string language,
            [FromBody] MergeAppResourceRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new MergeAppResourceCommand(
                id,
                ResourceLanguage.FromRoute(language),
                request.Configuration,
                request.Dictionary);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Apps (Admin)")
        .RequirePermissions(TenancyPermissions.App.Manage)
        .WithSummary("Tenancy_MergeAppResource")
        .WithDisplayName("Merge App Resource API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
