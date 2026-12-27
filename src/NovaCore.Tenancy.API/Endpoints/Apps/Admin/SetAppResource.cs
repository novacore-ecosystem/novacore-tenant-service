using NovaCore.Tenancy.Application.Features.Common;
using NovaCore.Tenancy.Application.Features.Apps.Commands.SetAppResource;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed record SetAppResourceRequest(
    string? ConfigurationJson,
    string? DictionaryJson);

public sealed class SetAppResourceEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set App Resource API",
        "",
        "## User story",
        "As a platform admin, I publish the configuration JSON and dictionary JSON an application serves to its clients.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:apps:update`.",
        "- Route values: `id`.",
        "- Both values are JSON text. `language` (max 10) selects the dictionary language.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/apps/{id:guid}/resources/{language}", async (
            [FromRoute] Guid id,
            [FromRoute] string language,
            [FromBody] SetAppResourceRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetAppResourceCommand(
                id,
                ResourceLanguage.FromRoute(language),
                request.ConfigurationJson,
                request.DictionaryJson);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Apps (Admin)")
        .RequirePermissions(TenancyPermissions.App.Update)
        .WithSummary("Tenancy_SetAppResource")
        .WithDisplayName("Set App Resource API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .WithDescription("A part that is not sent keeps its current value.")
        .Produces<ApiResponse<Guid>>();
    }
}
