using NovaCore.Tenancy.Application.Features.Common;
using NovaCore.Tenancy.Application.Features.Apps.Commands.RemoveAppResource;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed class RemoveAppResourceEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Remove App Resource API",
        "",
        "## User story",
        "As a platform admin, I remove the configuration or dictionary an application serves to its clients.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:apps:manage`.",
        "- Route values: `id`.",
        "- `language` is a supported language code, or `base` for the shared content; any other value is rejected.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/apps/{id:guid}/resources/{language}", async (
            [FromRoute] Guid id,
            [FromRoute] string language,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveAppResourceCommand(id, language);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Apps (Admin)")
        .RequirePermissions(TenancyPermissions.App.Manage)
        .WithSummary("Tenancy_RemoveAppResource")
        .WithDisplayName("Remove App Resource API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
