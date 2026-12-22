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
        "- Requires permission `tenant-service:apps:view`.",
        "- Route values: `id`. The language comes from the `Accept-Language` header; a missing or unsupported value gives the default language. `language` in the response is the one used. `base*` fields hold the content shared by every language.",
        "- Returns only what is stored at this level, not the merged result.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/apps/{id:guid}/resources", async (
            [FromRoute] Guid id,
            [FromHeader(Name = "Accept-Language")] string? acceptLanguage,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetAppResourceQuery(id, acceptLanguage);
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
