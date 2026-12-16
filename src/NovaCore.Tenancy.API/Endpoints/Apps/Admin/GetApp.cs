using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.Apps.DTOs;
using NovaCore.Tenancy.Application.Features.Apps.Queries.GetApp;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed class GetAppEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/apps/{id:guid}",
                async (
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
            .Produces<ApiResponse<AppDetailDto>>();
    }
}
