using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.Apps.Commands.RemoveAppResource;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed class RemoveAppResourceEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/apps/{id:guid}/resources",
                async (
                    [FromRoute] Guid id,
                    [FromQuery] string? language,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new RemoveAppResourceCommand(id, language);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Apps (Admin)")
            .RequirePermissions(TenancyPermissions.App.Manage)
            .WithSummary("Tenancy_RemoveAppResource")
            .WithDisplayName("Remove App Resource API")
            .Produces<ApiResponse<Guid>>();
    }
}
