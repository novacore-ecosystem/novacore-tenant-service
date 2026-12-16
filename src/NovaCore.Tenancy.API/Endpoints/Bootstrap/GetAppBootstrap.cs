using NovaCore.BuildingBlock.SharedKernel.Constants;
using NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;
using NovaCore.Tenancy.Application.Features.Bootstrap.Queries.GetAppBootstrap;

namespace NovaCore.Tenancy.API.Endpoints.Bootstrap;

public sealed class GetAppBootstrapEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/bootstrap",
                async (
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
            .Produces<ApiResponse<AppBootstrapDto>>()
            .Produces(StatusCodes.Status304NotModified);
    }
}
