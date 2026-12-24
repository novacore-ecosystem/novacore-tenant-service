using NovaCore.Tenancy.Application.Features.Tenants.DTOs;
using NovaCore.Tenancy.Application.Features.Tenants.Queries.ListTenants;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public sealed class ListTenantsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Tenants API",
        "",
        "## User story",
        "As a platform admin, I search and page through tenants.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:view`.",
        "- `search` max 200. `pageNumber` starts at 1; `pageSize` is limited by the service.",
    ];

    private static readonly string[] _description =
    [
        "## List Tenants",
        "",
        "### Query Parameters",
        "- **search**: optional, part of the name or an exact code",
        "- **page**: 1-based page number, default 1",
        "- **pageSize**: items per page, default 20, at most 100",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tenants", async (
            [FromQuery] string? search,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListTenantsQuery(
                search,
                page ?? 1,
                pageSize ?? 20);
            var response = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<TenantListItemDto>>.Ok(response);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.View)
        .WithSummary("Tenancy_ListTenants")
        .WithDisplayName("List Tenants API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .WithDescription(_description.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<TenantListItemDto>>>();
    }
}
