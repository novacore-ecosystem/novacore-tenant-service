using NovaCore.Tenancy.Application.Features.PublicLookup.DTOs;
using NovaCore.Tenancy.Application.Features.PublicLookup.Queries.SearchPublicTenants;

namespace NovaCore.Tenancy.API.Endpoints.PublicLookup;

public sealed class SearchPublicTenantsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Public Tenants API",
        "",
        "## User story",
        "As a user of a shared app, I look up my tenant by name or code before signing in.",
        "",
        "## Notes",
        "- Public endpoint, rate limited. Meant for admin pages with few users.",
        "- `search` is required, 2 to 200 characters. Only active tenants are returned, with name and code only.",
        "- `take` defaults to 10, at most 20.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/public/tenants", async (
            [FromQuery] string? search,
            [FromQuery] int? take,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new SearchPublicTenantsQuery(
                search ?? string.Empty,
                take ?? 10);
            var response = await sender.Send(query, ct);
            return ApiResponse<PublicTenantDto[]>.Ok(response);
        })
        .WithTags("Public lookup")
        .AllowAnonymous()
        .RequireRateLimiting(DependencyInjection.PublicLookupRateLimit)
        .WithSummary("Tenancy_SearchPublicTenants")
        .WithDisplayName("Search Public Tenants API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PublicTenantDto[]>>();
    }
}
