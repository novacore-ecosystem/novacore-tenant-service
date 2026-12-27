using NovaCore.Tenancy.Application.Features.Apps.Commands.ResetAppRegistration;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed class ResetAppRegistrationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Reset App Registration API",
        "",
        "## User story",
        "As a platform admin, I drop the registration rules so the level above decides again.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:apps:update`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/apps/{id:guid}/settings/registration", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ResetAppRegistrationCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Apps (Admin)")
        .RequirePermissions(TenancyPermissions.App.Update)
        .WithSummary("Tenancy_ResetAppRegistration")
        .WithDisplayName("Reset App Registration API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
