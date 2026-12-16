using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.Apps.Commands.CreateAppClient;
using NovaCore.Tenancy.Application.Features.Apps.DTOs;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed record CreateAppClientRequest(
    string Name,
    DateTime? ExpiresAt);

public sealed class CreateAppClientEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/apps/{id:guid}/clients",
                async (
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
            .RequirePermissions(TenancyPermissions.App.Manage)
            .WithSummary("Tenancy_CreateAppClient")
            .WithDisplayName("Create App Client API")
            .Produces<ApiResponse<AppClientCreatedDto>>();
    }
}
