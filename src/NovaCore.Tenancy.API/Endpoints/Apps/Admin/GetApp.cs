using NovaCore.Tenancy.Application.Features.Apps.DTOs;
using NovaCore.Tenancy.Application.Features.Apps.Queries.GetApp;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed class GetAppEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get App API",
        "",
        "## User story",
        "As a platform admin, I read an application with its settings, resources and clients.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:apps:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/apps/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetAppQuery(id);
            var response = await sender.Send(query, ct);
            return ApiResponse<AppDetailDto>.Ok(response);
        })
        .WithTags("Apps (Admin)")
        .RequirePermissions(TenancyPermissions.App.View)
        .WithSummary("Tenancy_GetApp")
        .WithDisplayName("Get App API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<AppDetailDto>>();
    }
}
