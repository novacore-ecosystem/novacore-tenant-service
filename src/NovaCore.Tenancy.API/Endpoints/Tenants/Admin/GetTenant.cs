using NovaCore.Tenancy.Application.Features.Tenants.DTOs;
using NovaCore.Tenancy.Application.Features.Tenants.Queries.GetTenant;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public sealed class GetTenantEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Tenant API",
        "",
        "## User story",
        "As a platform admin, I read one tenant.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tenants/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var response = await sender.Send(
                new GetTenantQuery(id),
                ct);
            return ApiResponse<TenantDetailDto>.Ok(response);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.View)
        .WithSummary("Tenancy_GetTenant")
        .WithDisplayName("Get Tenant API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<TenantDetailDto>>();
    }
}
