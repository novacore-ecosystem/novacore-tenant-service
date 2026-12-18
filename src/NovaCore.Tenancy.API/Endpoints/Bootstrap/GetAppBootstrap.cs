using NovaCore.BuildingBlock.SharedKernel.Constants;
using NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;
using NovaCore.Tenancy.Application.Features.Bootstrap.Queries.GetAppBootstrap;

namespace NovaCore.Tenancy.API.Endpoints.Bootstrap;

public sealed class GetAppBootstrapEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get App Bootstrap API",
        "",
        "## User story",
        "As a frontend, I fetch the merged configuration, dictionary and branding for my client key.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- Public endpoint; send the client key in the tenant client key header and an optional `language` (max 10).",
        "- Send the last `version` in `If-None-Match`; when it is unchanged the response says so and carries no body.",
        "- An unknown, revoked or expired client key returns 401.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/bootstrap", async (
            [FromHeader(Name = HeaderKeyConstant.TenantClientKey)] string clientKey,
            [FromHeader(Name = "If-None-Match")] string? knownVersion,
            [FromQuery] string? language,
            HttpContext httpContext,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetAppBootstrapQuery(
                clientKey,
                language,
                knownVersion?.Trim('"'));
            var result = await sender.Send(query, ct);
            if (result.NotModified)
                return Results.StatusCode(
                    StatusCodes.Status304NotModified);

            httpContext.Response.Headers.ETag = $"\"{result.Bootstrap!.Version}\"";

            return Results.Json(
                ApiResponse<AppBootstrapDto>.Ok(result.Bootstrap));
        })
        .WithTags("Bootstrap")
        .AllowAnonymous()
        .WithSummary("Tenancy_GetAppBootstrap")
        .WithDisplayName("Get App Bootstrap API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<AppBootstrapDto>>()
        .Produces(StatusCodes.Status304NotModified);
    }
}
