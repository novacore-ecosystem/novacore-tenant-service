using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.Apps.Commands.CreateApp;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed record CreateAppRequest(
    string Code,
    string Name,
    string? Description);

public sealed class CreateAppEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/apps",
                async (
                    [FromBody] CreateAppRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CreateAppCommand(
                        request.Code,
                        request.Name,
                        request.Description);
                    var id = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Apps (Admin)")
            .RequirePermissions(TenancyPermissions.App.Manage)
            .WithSummary("Tenancy_CreateApp")
            .WithDisplayName("Create App API")
            .Produces<ApiResponse<Guid>>();
    }
}
