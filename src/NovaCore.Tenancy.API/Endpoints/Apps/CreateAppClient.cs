using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.Apps.Commands.CreateAppClient;
using NovaCore.Tenancy.Application.Features.Apps.Commands.RevokeAppClient;
using NovaCore.Tenancy.Application.Features.Apps.DTOs;

namespace NovaCore.Tenancy.API.Endpoints.Apps;

public sealed record CreateAppClientRequest(
    string Name,
    DateTime? ExpiresAt);

public sealed class AppClientEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/apps/{id:guid}/clients", async (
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
        .WithTags("Apps")
        .RequirePermissions(TenancyPermissions.App.Manage)
        .WithSummary("Tenancy_CreateAppClient")
        .WithDisplayName("Create App Client API")
        .Produces<ApiResponse<AppClientCreatedDto>>();

        app.MapPut("/app-clients/{id:guid}/revoke", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RevokeAppClientCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Apps")
        .RequirePermissions(TenancyPermissions.App.Manage)
        .WithSummary("Tenancy_RevokeAppClient")
        .WithDisplayName("Revoke App Client API")
        .Produces<ApiResponse<Guid>>();
    }
}
