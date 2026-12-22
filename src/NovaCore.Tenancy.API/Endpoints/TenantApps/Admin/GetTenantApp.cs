using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Application.Features.TenantApps.Queries.GetTenantApp;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class GetTenantAppEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Tenant App API",
        "",
        "## User story",
        "As a tenant admin, I read one app grant of a tenant with its settings, resources and clients.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tenant-apps/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetTenantAppQuery(id);
            var response = await sender.Send(query, ct);
            return ApiResponse<TenantAppDetailDto>.Ok(response);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.View)
        .WithSummary("Tenancy_GetTenantApp")
        .WithDisplayName("Get Tenant App API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<TenantAppDetailDto>>();
    }
}
