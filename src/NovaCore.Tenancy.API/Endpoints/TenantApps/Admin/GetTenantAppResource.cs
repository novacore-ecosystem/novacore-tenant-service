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
        "- Requires permission `tenant-service:tenants:view`.",
        "- Route values: `id`. The language comes from the `Accept-Language` header; a missing or unsupported value gives the default language. `language` in the response is the one used. `base*` fields hold the content shared by every language.",
        "- Returns only what is stored at this level, not the merged result.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tenant-apps/{id:guid}/resources", async (
            [FromRoute] Guid id,
            [FromHeader(Name = "Accept-Language")] string? acceptLanguage,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetTenantAppResourceQuery(id, acceptLanguage);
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
