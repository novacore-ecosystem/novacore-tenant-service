using NovaCore.Tenancy.Application.Features.Apps.Commands.ResetAppLanguage;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed class ResetAppLanguageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Reset App Language API",
        "",
        "## User story",
        "As a platform admin, I drop the language rules so the level above decides again.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:apps:update`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/apps/{id:guid}/settings/language", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ResetAppLanguageCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Apps (Admin)")
        .RequirePermissions(TenancyPermissions.App.Update)
        .WithSummary("Tenancy_ResetAppLanguage")
        .WithDisplayName("Reset App Language API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
