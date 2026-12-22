using NovaCore.Tenancy.Application.Features.Tenants.DTOs;
using NovaCore.Tenancy.Application.Features.Tenants.Queries.GetTenantsOverview;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public sealed class GetTenantsOverviewEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Tenants Overview API",
        "",
        "## User story",
        "As a platform admin, I see tenant counts and how many apps each tenant uses.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:view`.",
        "- Counts skip deleted tenants. Only active tenant-app links count as used apps.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tenants/overview", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetTenantsOverviewQuery();
            var response = await sender.Send(query, ct);
            return ApiResponse<TenantsOverviewDto>.Ok(response);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.View)
        .WithSummary("Tenancy_GetTenantsOverview")
        .WithDisplayName("Get Tenants Overview API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<TenantsOverviewDto>>();
    }
}
