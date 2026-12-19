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
        "- Requires permission `app:manage`.",
        "- Route values: `id`. `language` (max 10) selects the language; without it the content is the fallback.",
        "- Objects merge key by key, other values and arrays are replaced, and a null removes its key.",
        "- A part that is not sent stays as it is.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPatch("/admin/apps/{id:guid}/resources", async (
            [FromRoute] Guid id,
            [FromQuery] string? language,
            [FromBody] MergeAppResourceRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new MergeAppResourceCommand(
                id,
                language,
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
