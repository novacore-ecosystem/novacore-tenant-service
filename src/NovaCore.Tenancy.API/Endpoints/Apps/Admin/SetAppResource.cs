using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.Apps.Commands.SetAppResource;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed record SetAppResourceRequest(
    string? ConfigurationJson,
    string? DictionaryJson);

public sealed class SetAppResourceEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/apps/{id:guid}/resources",
                async (
                    [FromRoute] Guid id,
                    [FromQuery] string? language,
                    [FromBody] SetAppResourceRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SetAppResourceCommand(
                        id,
                        language,
                        request.ConfigurationJson,
                        request.DictionaryJson);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Apps (Admin)")
            .RequirePermissions(TenancyPermissions.App.Manage)
            .WithSummary("Tenancy_SetAppResource")
            .WithDisplayName("Set App Resource API")
            .WithDescription("Without a language the content is the fallback. A part that is not sent keeps its current value.")
            .Produces<ApiResponse<Guid>>();
    }
}
