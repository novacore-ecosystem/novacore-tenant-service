using NovaCore.Tenancy.Application.Features.Common;
using NovaCore.Tenancy.Application.Features.TenantApps.Queries.GetTenantAppResource;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class GetTenantAppResourceEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get TenantApp Resource API",
        "",
        "## User story",
        "As an admin, I read the configuration and dictionary stored for one language.",
        "",
        "## Notes",
        "- Requires permission `tenant:view`.",
        "- Route values: `id`. `language` (max 10) selects the language; without it the fallback is read.",
        "- Returns only what is stored at this level, not the merged result.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tenant-apps/{id:guid}/resources", async (
            [FromRoute] Guid id,
            [FromQuery] string? language,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetTenantAppResourceQuery(id, language);
            var response = await sender.Send(query, ct);
            return ApiResponse<ResourceDto>.Ok(response);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.View)
        .WithSummary("Tenancy_GetTenantAppResource")
        .WithDisplayName("Get TenantApp Resource API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ResourceDto>>();
    }
}
