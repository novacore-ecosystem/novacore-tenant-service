using NovaCore.Tenancy.Application.Features.PublicLookup.DTOs;
using NovaCore.Tenancy.Application.Features.PublicLookup.Queries.GetPublicClientKey;

namespace NovaCore.Tenancy.API.Endpoints.PublicLookup;

public sealed class GetPublicClientKeyEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Public Client Key API",
        "",
        "## User story",
        "As a shared app, I get the client key of my app for the tenant the user picked.",
        "",
        "## Notes",
        "- Public endpoint, rate limited. Meant for admin pages with few users.",
        "- Returns the public client key only. An unknown tenant, an inactive tenant or app, or an app not granted all answer 404.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/public/tenants/{tenantCode}/apps/{appCode}/client-key", async (
            [FromRoute] string tenantCode,
            [FromRoute] string appCode,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetPublicClientKeyQuery(tenantCode, appCode);
            var response = await sender.Send(query, ct);
            return ApiResponse<PublicClientKeyDto>.Ok(response);
        })
        .WithTags("Public lookup")
        .AllowAnonymous()
        .RequireRateLimiting(DependencyInjection.PublicLookupRateLimit)
        .WithSummary("Tenancy_GetPublicClientKey")
        .WithDisplayName("Get Public Client Key API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PublicClientKeyDto>>();
    }
}
