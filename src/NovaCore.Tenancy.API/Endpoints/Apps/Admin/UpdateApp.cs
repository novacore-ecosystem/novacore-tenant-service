using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.Apps.Commands.UpdateApp;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed record UpdateAppRequest(
    string Name,
    string? Description,
    bool IsActive);

public sealed class UpdateAppEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/apps/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromBody] UpdateAppRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new UpdateAppCommand(
                        id,
                        request.Name,
                        request.Description,
                        request.IsActive);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Apps (Admin)")
            .RequirePermissions(TenancyPermissions.App.Manage)
            .WithSummary("Tenancy_UpdateApp")
            .WithDisplayName("Update App API")
            .Produces<ApiResponse<Guid>>();
    }
}
