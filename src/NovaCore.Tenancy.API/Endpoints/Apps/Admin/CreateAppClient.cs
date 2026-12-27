using NovaCore.Tenancy.Application.Features.Apps.Commands.CreateAppClient;
using NovaCore.Tenancy.Application.Features.Apps.DTOs;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed record CreateAppClientRequest(
    string Name,
    DateTime? ExpiresAt);

public sealed class CreateAppClientEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create App Client API",
        "",
        "## User story",
        "As a platform admin, I issue a public client key for an application so its frontend can bootstrap.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:apps:create-client`.",
        "- Route values: `id`.",
        "- The response contains the new client id and its public key. `expiresAt` is optional (UTC).",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/apps/{id:guid}/clients", async (
            [FromRoute] Guid id,
            [FromBody] CreateAppClientRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateAppClientCommand(
                id,
                request.Name,
                request.ExpiresAt);
            var response = await sender.Send(command, ct);
            return ApiResponse<AppClientCreatedDto>.Ok(response);
        })
        .WithTags("Apps (Admin)")
        .RequirePermissions(TenancyPermissions.App.CreateClient)
        .WithSummary("Tenancy_CreateAppClient")
        .WithDisplayName("Create App Client API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<AppClientCreatedDto>>();
    }
}
