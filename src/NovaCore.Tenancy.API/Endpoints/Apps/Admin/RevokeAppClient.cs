using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.Apps.Commands.RevokeAppClient;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed class RevokeAppClientEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/app-clients/{id:guid}/revoke",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new RevokeAppClientCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Apps (Admin)")
            .RequirePermissions(TenancyPermissions.App.Manage)
            .WithSummary("Tenancy_RevokeAppClient")
            .WithDisplayName("Revoke App Client API")
            .Produces<ApiResponse<Guid>>();
    }
}
