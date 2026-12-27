using NovaCore.Tenancy.Application.Features.Apps.Commands.RevokeAppClient;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed class RevokeAppClientEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Revoke App Client API",
        "",
        "## User story",
        "As a platform admin, I revoke a client key so it can no longer bootstrap.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:apps:revoke-client`.",
        "- Route values: `id`.",
        "- A revoked key stays revoked; issue a new client for a replacement.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/app-clients/{id:guid}/revoke", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RevokeAppClientCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Apps (Admin)")
        .RequirePermissions(TenancyPermissions.App.RevokeClient)
        .WithSummary("Tenancy_RevokeAppClient")
        .WithDisplayName("Revoke App Client API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
