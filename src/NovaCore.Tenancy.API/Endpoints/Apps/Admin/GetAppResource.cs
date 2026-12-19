using NovaCore.Tenancy.Application.Features.Common;
using NovaCore.Tenancy.Application.Features.Apps.Queries.GetAppResource;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed class GetAppResourceEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get App Resource API",
        "",
        "## User story",
        "As an admin, I read the configuration and dictionary stored for one language.",
        "",
        "## Notes",
        "- Requires permission `app:view`.",
        "- Route values: `id`. `language` (max 10) selects the language; without it the fallback is read.",
        "- Returns only what is stored at this level, not the merged result.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/apps/{id:guid}/resources", async (
            [FromRoute] Guid id,
            [FromQuery] string? language,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetAppResourceQuery(id, language);
            var response = await sender.Send(query, ct);
            return ApiResponse<ResourceDto>.Ok(response);
        })
        .WithTags("Apps (Admin)")
        .RequirePermissions(TenancyPermissions.App.View)
        .WithSummary("Tenancy_GetAppResource")
        .WithDisplayName("Get App Resource API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ResourceDto>>();
    }
}
