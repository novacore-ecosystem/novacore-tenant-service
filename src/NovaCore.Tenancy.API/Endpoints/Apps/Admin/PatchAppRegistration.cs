using NovaCore.Tenancy.Application.Features.Apps.Commands.PatchAppRegistration;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed class PatchAppRegistrationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Patch App Registration API",
        "",
        "## User story",
        "As a platform admin, I change some registration rules without sending the whole group.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:apps:update`.",
        "- Route values: `id`.",
        "- A property that is not sent or is null keeps its current value, at any depth.",
        "- Use the reset endpoint to drop the group and inherit again.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPatch("/admin/apps/{id:guid}/settings/registration", async (
            [FromRoute] Guid id,
            [FromBody] RegistrationSettings request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new PatchAppRegistrationCommand(id, request);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Apps (Admin)")
        .RequirePermissions(TenancyPermissions.App.Update)
        .WithSummary("Tenancy_PatchAppRegistration")
        .WithDisplayName("Patch App Registration API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
