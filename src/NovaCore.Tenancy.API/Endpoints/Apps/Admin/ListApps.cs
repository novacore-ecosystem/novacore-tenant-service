using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.Apps.DTOs;
using NovaCore.Tenancy.Application.Features.Apps.Queries.ListApps;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed class ListAppsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/apps",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListAppsQuery();
                    var response = await sender.Send(query, ct);
                    return ApiResponse<AppListItemDto[]>.Ok(response);
                })
            .WithTags("Apps (Admin)")
            .RequirePermissions(TenancyPermissions.App.View)
            .WithSummary("Tenancy_ListApps")
            .WithDisplayName("List Apps API")
            .Produces<ApiResponse<AppListItemDto[]>>();
    }
}
